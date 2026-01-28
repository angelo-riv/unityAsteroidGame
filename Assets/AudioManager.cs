using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance; //static means all audio managers only point to one audiomanager instance

    AudioSource audioSource;

    private void Awake() {
        if (instance != null && instance != this) { //if instance is not empty and if instance is set to something and its not this instance of the class
            Destroy(this); //destroy duplicate instance
            return;
        }

        //Debug.Log("test");
        instance = this; 
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySFX(AudioClip clip, float volumeScale) { 
        audioSource.PlayOneShot(clip, volumeScale); // plays single sound effects but not at same time
    }
}
