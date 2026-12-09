using UnityEngine;
public class PanelTrigger : MonoBehaviour {
    public FinalLevelManager manager;
    private void OnTriggerEnter(Collider other) {
        if(other.CompareTag("Player")) { manager.ShowChoice(); }
    }
}