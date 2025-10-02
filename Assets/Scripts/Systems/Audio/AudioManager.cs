using UnityEngine;
public class AudioManager : MonoBehaviour
{
    public PoolingManager poolingManager;
    public void OneShot()
    {
        var go = poolingManager.Spawn(this.gameObject.transform.position, Vector3.zero,null);
        var ac = go.GetComponent<HandgunAudioSource>();
        if (ac == null) return;
        ac.Play();
    }
}