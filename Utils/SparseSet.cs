using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace AphidLib.Utils;

/// <summary>
/// The <see cref="SparseSet{T}"/> struct.
/// <br/><br/>
/// Implements a collection of <typeparamref name="T"/> instances indexed by their respective IDs.
/// </summary>
/// <typeparam name="T"></typeparam>
public struct SparseSet<T> : IEnumerable<T>, IDisposable //Implementation was provided by Nakamurash. Thank you!
{
    public uint Capacity { get; set; }

    public uint Count { get; set; }

    private T[] _data;
    private uint[] _dense;
    private uint[] _sparse;

    private const uint INVALID = uint.MaxValue;

    private const MethodImplOptions _inline_flags = MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization;

    public SparseSet(uint capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity, nameof(capacity));
        Capacity = capacity;
        _data = new T[capacity];
        _dense = new uint[capacity];
        _sparse = new uint[capacity];

        Array.Fill(_sparse, INVALID);
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return _data[i];
    }

    IEnumerator IEnumerable.GetEnumerator()
        => GetEnumerator();

    [MethodImpl(_inline_flags)]
    public ref T Get(uint index)
    {
        if (index >= Capacity || _sparse[index] == INVALID)
            throw new IndexOutOfRangeException("");

        return ref _data[_sparse[index]];
    }

    [MethodImpl(_inline_flags)]
    public bool Has(uint ID)
        => ID < Capacity && _sparse[ID] != INVALID;

    public bool TryGet(uint ID, [MaybeNullWhen(false)] out T result)
    {
        result = default;
        if (!Has(ID))
            return false;

        result = Get(ID);
        return true;
    }

    public bool Add(uint ID, T instance)
    {
        if (Has(ID))
            return false;

        EnsureCapacity(ID + 1);
        if (Count >= Capacity)
            Resize(Capacity * 2);

        _data[Count] = instance;
        _sparse[ID] = Count;
        _dense[Count] = ID;
        Count++;
        return true;
    }

    public void Set(uint ID, T instance)
    {
        EnsureCapacity(ID + 1);
        if (!Has(ID))
        {
            Add(ID, instance);
            return;
        }

        _data[_dense[_sparse[ID]]] = instance;
    }

    public bool Remove(uint ID)
    {
        if (!Has(ID))
            return false;

        var index = _sparse[ID];
        var lastCount = Count - 1;
        var lastID = _dense[lastCount];
        if (index != lastCount)
        {
            _data[index] = _data[lastCount];
            _dense[index] = lastID;
            _sparse[lastID] = index;
        }

        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            _data[lastCount] = default!;

        _sparse[ID] = INVALID;
        Count--;
        return true;
    }

    public void EnsureCapacity(uint cap)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(cap, nameof(cap));
        if (cap <= Capacity)
            return;

        var nuCap = BitOperations.RoundUpToPowerOf2(cap);
        Resize(nuCap);
    }

    public void Resize(uint size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        if (size < Count)
        {
            ReadOnlySpan<uint> removedIDs = _dense.AsSpan((int)size, (int)(Count - size));
            foreach (var ID in removedIDs)
                if (ID < _sparse.Length)
                    _sparse[ID] = INVALID;

            Count = size;
        }

        Array.Resize(ref _data, (int)size);
        Array.Resize(ref _dense, (int)size);
        uint[] nuSparse = new uint[size];
        Array.Fill(nuSparse, INVALID);
        int copyLen = (int)Math.Min(_sparse.Length, size);
        Array.Copy(_sparse, nuSparse, copyLen);
        _sparse = nuSparse;
        Capacity = size;
    }

    public void Clear()
    {
        if (Count <= 0)
            return;

        Array.Clear(_data);
        Array.Fill(_sparse, INVALID);
        Count = 0;
    }

    public void Dispose()
    {
        _data = null;
        _dense = null;
        _sparse = null;
    }
}