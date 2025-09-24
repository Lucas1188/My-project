using UnityEngine;

public interface IWieldable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string GetWeaponName();
    public void Wielded(int previous, WeaponsController weaponsController);
    public void UnWielded(int next, WeaponsController weaponsController);
}
