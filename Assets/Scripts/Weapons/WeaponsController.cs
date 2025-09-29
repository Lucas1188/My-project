using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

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
    private WeaponControllerActions weaponInputActions;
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
        weaponInputActions = new();

        weaponInputActions.WeaponsControl.PrimaryFire.started += (i) =>
        {
            Debug.Log("Invoke Primary fire");
            OnActionStateChanged?.Invoke(WeaponAction.PrimaryFire);
        };
        weaponInputActions.WeaponsControl.PrimaryFire.canceled += (i) =>
        {
            Debug.Log("Invoke Primary Released");
            OnActionStateChanged?.Invoke(WeaponAction.PrimaryRelease);
        };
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
        if (_current_weapon != null)
        {
            _current_weapon.UnWielded(i, this);
            _weaponDictionary[i].Wielded(_weaponIndex, this);
        }
        else
        {
            _weaponDictionary[i].Wielded(i, this);
            _weaponIndex = i;
        }
        _current_weapon = _weaponDictionary[i];
        _weaponIndex = i;
    }
    private void OnEnable()
    {
        weaponInputActions?.Enable();
    }
    private void OnDisable()
    {
        weaponInputActions?.Disable();
    }
    public Vector3 AimDirection()
    {
        return Vector3.right * Mathf.Sign(this.transform.lossyScale.x);
    }
    public void Update()
    {
        Debug.DrawLine(this.transform.position, AimDirection()*10+this.transform.position, Color.red);
    }

}