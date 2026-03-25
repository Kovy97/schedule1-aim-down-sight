using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MelonLoader;
using MelonLoader.Utils;
using Il2CppScheduleOne.AvatarFramework;
using Il2CppScheduleOne.Equipping;
using Il2CppScheduleOne.PlayerScripts;
using UnityEngine;

[assembly: MelonInfo(typeof(ADSMod.Core), "A.D.S - Aim Down Sight", "2.0.1", "Kowyx")]
[assembly: MelonGame("TVGS", "Schedule I")]

namespace ADSMod;

public class Core : MelonMod
{
    public static Core? Instance { get; private set; }

    public readonly Dictionary<string, WeaponProfile> Profiles = new();
    public WeaponProfile? ActiveProfile { get; private set; }

    private Equippable_RangedWeapon? _currentWeapon;
    private int _lastWeaponInstanceId;
    private ViewmodelAvatar? _viewmodelAvatar;
    private Vector3 _defaultOffset;
    private Vector3 _defaultRotOffset;
    private bool _hadWeapon;
    private bool _offsetReset;
    private bool _searchedThisAim;

    private const string SaveFileName = "ADSMod_profiles.json";

    private class ProfileSaveData
    {
        public float PosX { get; set; }
        public float PosY { get; set; }
        public float PosZ { get; set; }
        public float RotX { get; set; }
        public float RotY { get; set; }
        public float RotZ { get; set; }
    }

    public override void OnInitializeMelon()
    {
        Instance = this;
        Profiles["Equippable_RangedWeapon"] = new WeaponProfile("Equippable_RangedWeapon",
            new Vector3(-0.034f, 0.014f, -0.016f),
            new Vector3(-0.5f, -5f, 0f));
        Profiles["Equippable_Revolver"] = new WeaponProfile("Equippable_Revolver",
            new Vector3(-0.016f, 0.008f, 0f),
            new Vector3(-2f, -11f, 0f));
        LoadProfiles();
        LoggerInstance.Msg("ADS Mod v2.0.0 loaded!");
    }

    public override void OnUpdate()
    {
        // Check if cached weapon was destroyed/holstered
        if (_currentWeapon != null && _currentWeapon.WasCollected)
        {
            _currentWeapon = null;
            _searchedThisAim = false;
        }

        // If the player is dead or incapacitated, reset viewmodel offset and clear weapon state
        var localPlayerCheck = Player.Local;
        if (_currentWeapon != null && localPlayerCheck != null && localPlayerCheck.IsRagdolled)
        {
            if (_viewmodelAvatar == null)
                _viewmodelAvatar = ViewmodelAvatar.Instance;

            if (_viewmodelAvatar != null)
            {
                _viewmodelAvatar.SetOffset(_defaultOffset);
                _viewmodelAvatar.SetRotationOffset(_defaultRotOffset);
            }
            ActiveProfile = null;
            _currentWeapon = null;
            _viewmodelAvatar = null;
            _offsetReset = false;
            _hadWeapon = false;
            _searchedThisAim = false;
            return;
        }

        bool isAiming = Input.GetMouseButton(1);

        // Reset search flag when aim is released so next aim re-checks
        if (!isAiming)
            _searchedThisAim = false;

        // Only do the expensive FindObjectOfType when player starts aiming
        // and we don't have a weapon cached. This runs ONCE per aim press,
        // replacing the old 2-second timer that caused stutter.
        if (_currentWeapon == null && isAiming && !_searchedThisAim)
        {
            _searchedThisAim = true;
            var foundWeapon = UnityEngine.Object.FindObjectOfType<Equippable_RangedWeapon>();

            // Validate that the found weapon belongs to the local player.
            // In multiplayer, FindObjectOfType may return another player's weapon.
            if (foundWeapon != null)
            {
                var localPlayer = Player.Local;
                if (localPlayer != null)
                {
                    var weaponRoot = foundWeapon.transform.root;
                    if (weaponRoot == localPlayer.transform || weaponRoot == localPlayer.transform.root)
                        _currentWeapon = foundWeapon;
                    // else: weapon belongs to another player, ignore it
                }
                else
                {
                    // No local player reference available; fall back to using the weapon.
                    // NOTE: In multiplayer this may incorrectly pick up another player's weapon.
                    _currentWeapon = foundWeapon;
                }
            }
        }

        var weapon = _currentWeapon;
        int weaponId = weapon != null ? weapon.GetInstanceID() : 0;

        if (weapon != null && (!_hadWeapon || weaponId != _lastWeaponInstanceId))
            OnWeaponEquipped(weapon);
        else if (weapon == null && _hadWeapon)
            OnWeaponUnequipped();

        _lastWeaponInstanceId = weaponId;
        _hadWeapon = weapon != null;

        if (_currentWeapon != null && ActiveProfile != null)
            ApplyADSOffset();
    }

    public override void OnSceneWasUnloaded(int buildIndex, string sceneName)
    {
        _viewmodelAvatar = null;
        _currentWeapon = null;
        _hadWeapon = false;
        _searchedThisAim = false;
    }

    private void OnWeaponEquipped(Equippable_RangedWeapon weapon)
    {
        string typeName = weapon.GetIl2CppType().Name;
        LoggerInstance.Msg($"Weapon equipped: {typeName}");

        if (!Profiles.TryGetValue(typeName, out var profile))
        {
            profile = new WeaponProfile(typeName);
            Profiles[typeName] = profile;
            SaveProfiles();
        }

        ActiveProfile = profile;
        _defaultOffset = weapon.ViewmodelAvatarOffset;
        _defaultRotOffset = weapon.ViewmodelAvatarRotationOffset;
        _offsetReset = false;
    }

    private void OnWeaponUnequipped()
    {
        if (_viewmodelAvatar == null)
            _viewmodelAvatar = ViewmodelAvatar.Instance;

        if (_viewmodelAvatar != null)
        {
            _viewmodelAvatar.SetOffset(_defaultOffset);
            _viewmodelAvatar.SetRotationOffset(_defaultRotOffset);
        }
        ActiveProfile = null;
        _currentWeapon = null;
        _viewmodelAvatar = null;
        _offsetReset = false;
    }

    private void ApplyADSOffset()
    {
        if (_currentWeapon == null || ActiveProfile == null)
            return;

        float aim = _currentWeapon.Aim;

        if (aim <= 0f)
        {
            if (_offsetReset)
                return;

            if (_viewmodelAvatar == null)
                _viewmodelAvatar = ViewmodelAvatar.Instance;
            if (_viewmodelAvatar == null)
                return;

            _viewmodelAvatar.SetOffset(_defaultOffset);
            _viewmodelAvatar.SetRotationOffset(_defaultRotOffset);
            _offsetReset = true;
            return;
        }

        _offsetReset = false;

        if (_viewmodelAvatar == null)
            _viewmodelAvatar = ViewmodelAvatar.Instance;
        if (_viewmodelAvatar == null)
            return;

        Vector3 adsPos = _defaultOffset + ActiveProfile.PositionOffset;
        Vector3 adsRot = _defaultRotOffset + ActiveProfile.RotationOffset;

        _viewmodelAvatar.SetOffset(Vector3.Lerp(_defaultOffset, adsPos, aim));
        _viewmodelAvatar.SetRotationOffset(Vector3.Lerp(_defaultRotOffset, adsRot, aim));
    }

    private void LoadProfiles()
    {
        try
        {
            string path = Path.Combine(MelonEnvironment.UserDataDirectory, SaveFileName);
            if (!File.Exists(path)) return;

            string json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<Dictionary<string, ProfileSaveData>>(json);
            if (data == null) return;

            foreach (var kv in data)
            {
                var posOffset = new Vector3(kv.Value.PosX, kv.Value.PosY, kv.Value.PosZ);
                var rotOffset = new Vector3(kv.Value.RotX, kv.Value.RotY, kv.Value.RotZ);

                if (Profiles.TryGetValue(kv.Key, out var existing))
                {
                    existing.PositionOffset = posOffset;
                    existing.RotationOffset = rotOffset;
                }
                else
                {
                    Profiles[kv.Key] = new WeaponProfile(kv.Key, posOffset, rotOffset);
                }
            }
            LoggerInstance.Msg($"Loaded {data.Count} profile(s) from {SaveFileName}");
        }
        catch (Exception ex)
        {
            LoggerInstance.Warning($"Failed to load profiles: {ex.Message}");
        }
    }

    public void SaveProfiles()
    {
        try
        {
            string path = Path.Combine(MelonEnvironment.UserDataDirectory, SaveFileName);
            var data = new Dictionary<string, ProfileSaveData>();

            foreach (var kv in Profiles)
            {
                data[kv.Key] = new ProfileSaveData
                {
                    PosX = kv.Value.PositionOffset.x,
                    PosY = kv.Value.PositionOffset.y,
                    PosZ = kv.Value.PositionOffset.z,
                    RotX = kv.Value.RotationOffset.x,
                    RotY = kv.Value.RotationOffset.y,
                    RotZ = kv.Value.RotationOffset.z
                };
            }

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
            LoggerInstance.Msg($"Saved {data.Count} profile(s) to {SaveFileName}");
        }
        catch (Exception ex)
        {
            LoggerInstance.Warning($"Failed to save profiles: {ex.Message}");
        }
    }

    public override void OnApplicationQuit()
    {
        SaveProfiles();
    }

    // FindObjectOfType is no longer called on a timer.
    // It's called directly from OnUpdate only when the player aims.

    public static string FormatVec(Vector3 v) => $"({v.x:F4}, {v.y:F4}, {v.z:F4})";
}
