using UnityEngine;
namespace GardenBots.Assets
{
    // Visual adapter only. Your own gameplay/OOP Robot class can call these methods.
    public sealed class GardenBotVisuals : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] ParticleSystem workEffect;
        [SerializeField] ParticleSystem successEffect;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip workSound;
        [SerializeField] AudioClip successSound;
        [SerializeField] bool showcaseLoop;
        float nextShowcase;
        public void Configure(Animator a, ParticleSystem work, ParticleSystem success, AudioSource source, AudioClip workClip, AudioClip successClip)
        { animator=a; workEffect=work; successEffect=success; audioSource=source; workSound=workClip; successSound=successClip; }
        public void SetMoving(bool moving) { if(animator) animator.SetBool("Moving", moving); }
        [ContextMenu("Preview Work (Play Mode)")]
        public void PlayWork() { if(!Application.isPlaying) return; if(animator) animator.SetTrigger("Work"); if(workEffect) workEffect.Play(true); if(audioSource && workSound) audioSource.PlayOneShot(workSound); }
        [ContextMenu("Preview Success (Play Mode)")]
        public void PlaySuccess() { if(!Application.isPlaying) return; if(animator) animator.SetTrigger("Success"); if(successEffect) successEffect.Play(true); if(audioSource && successSound) audioSource.PlayOneShot(successSound); }
        void OnEnable() { nextShowcase=Time.time+2f+Random.Range(0f,3f); }
        void Update() { if(showcaseLoop && Time.time>=nextShowcase) { PlayWork(); nextShowcase=Time.time+4f+Random.Range(0f,3f); } }
    }
}
