using System;
using Unity.Netcode;
using UnityEngine;

public struct PlayerData_David : IEquatable<PlayerData_David>, INetworkSerializable
{
    public ulong clientId;

    public bool Equals(PlayerData_David other)
    {
        return clientId == other.clientId;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref clientId);
    }
}
