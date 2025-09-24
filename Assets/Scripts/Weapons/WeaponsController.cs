using System.Collections.Generic;
using UnityEngine;

public class WeaponsController : MonoBehaviour
{
    public enum WeaponAction
    {
        None,
        PrimaryFire,
        SecondaryFire,
        PrimaryRelease,
        SecondaryRelease,
    }
    public List<GameObject> Weapons;
    private Dictionary<int, IWieldable> _weaponDictionary = new();
    private IWieldable _current_weapon; //For now we stick to one
    [SerializeField]
    private int _weaponIndex = -1;
    private string[] _weaponNames;
    public delegate void ActionStateChanged(WeaponAction newWeaponAction);
    public event ActionStateChanged OnActionStateChanged;
    public void Awake()
    {
        var i = 0;
        List<string> names = new();
        foreach (var weapon in Weapons)
        {
            var iweapon = weapon.gameObject.GetComponent<IWieldable>();
            if (iweapon == null)
            {
                continue;
            }
            _weaponDictionary.Add(i, iweapon);
            names.Add(iweapon.GetWeaponName());
            i++;
        }
        _weaponNames = names.ToArray();
    }
    public void Start()
    {
        if (_weaponIndex >= 0 && _weaponDictionary.ContainsKey(_weaponIndex))
        {
            WieldWeapon(_weaponIndex);
        }
        else
        {
            WieldWeapon(0);
        }
    }
    public string[] GetWeaponNames()
    {
        return _weaponNames;
    }
    private void WieldWeapon(int i)
    {
        if (_current_weapon != null) {
            _current_weapon.UnWielded(i, this);
            _weaponDictionary[i].Wielded(_weaponIndex, this);
        } else {
            _weaponDictionary[i].Wielded(i, this);
            _weaponIndex = i;
        }
        _current_weapon = _weaponDictionary[i];
        _weaponIndex = i;
    }
    
}