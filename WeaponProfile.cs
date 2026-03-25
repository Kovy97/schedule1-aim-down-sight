using UnityEngine;

namespace ADSMod;

public class WeaponProfile
{
    public string WeaponType { get; }
    public Vector3 PositionOffset { get; set; }
    public Vector3 RotationOffset { get; set; }

    public WeaponProfile(string weaponType, Vector3 positionOffset, Vector3 rotationOffset)
    {
        WeaponType = weaponType;
        PositionOffset = positionOffset;
        RotationOffset = rotationOffset;
    }

    public WeaponProfile(string weaponType) : this(weaponType, Vector3.zero, Vector3.zero) { }
}
