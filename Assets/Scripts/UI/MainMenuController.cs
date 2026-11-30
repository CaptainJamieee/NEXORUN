using System;
using DG.Tweening;
using ImprovedTimers;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;

namespace Game
{
    public class MainMenuController : MonoBehaviour
    {    
        [Header("Rects")]
        [SerializeField] private RectTransform _blackStripe;
        [SerializeField] private RectTransform _topText;
        [SerializeField] private RectTransform _bottomText;
        [SerializeField] private RectTransform _version;

        [Header("Buttons")]
        [SerializeField] private UI_MainMenuButton _playButton;
        [SerializeField] private UI_MainMenuButton _settingsButton;
        [SerializeField] private UI_MainMenuButton _quitButton;

        private PlayerCutoffVFX _cutoffVFX;
        private CinemachineBasicMultiChannelPerlin _noise;

        [Inject]
        public void Construct(PlayerCutoffVFX cutoffVfx, CinemachineBasicMultiChannelPerlin noise)
        {
            if (cutoffVfx == null) throw new NullReferenceException("cutoffVfx");
            if (noise == null) throw new NullReferenceException("noise");

            _cutoffVFX = cutoffVfx;
            _noise = noise;
        } 

        private void OnEnable()
        {
            _playButton.Triggered += PlayTriggered;
            _settingsButton.Triggered += SettingsTriggered;
            _quitButton.Triggered += QuitTriggered;    
        }

        private void OnDisable()
        {
            _playButton.Triggered -= PlayTriggered;
            _settingsButton.Triggered -= SettingsTriggered;
            _quitButton.Triggered -= QuitTriggered;    
        }

        private void PlayTriggered()
        {
            Debug.Log("Play");
            HideAllButtons(0.35f, 0.2f, 0.2f);
            TweenTitleCard(0.3f);
            _cutoffVFX.Dissimilate(0.4f, 0.5f);
            
            DOTween.To(() => _noise.AmplitudeGain, x => _noise.AmplitudeGain = x, 0, 1f);

            var op = SceneManager.LoadSceneAsync("Game");
            op.allowSceneActivation = false;

            var timer = new CountdownTimer(1f);
            timer.OnTimerStop += () =>
            {   
                DOTween.KillAll();
                op.allowSceneActivation = true;
                timer.Dispose();
            };

            timer.Start();
        }

        private void SettingsTriggered()
        {
            Debug.Log("Settings");
        }

        private void QuitTriggered()
        {
            Application.Quit();
        }

        private void HideAllButtons(float pSpeed = 0.1f, float sSpeed = 0.1f, float qSpeed = 0.1f)
        {
            _playButton.Hide(pSpeed);
            _settingsButton.Hide(sSpeed);
            _quitButton.Hide(qSpeed);
        }

        private void TweenTitleCard(float delay = 0f)
        {
            _blackStripe.DOMoveX(-500, 2f).SetDelay(Mathf.Max(0, delay - 0.1f));
            _bottomText.DOMoveX(-600, 2.5f).SetDelay(delay + 0.1f);
            _topText.DOMoveX(-650, 3f).SetDelay(delay);
            _version.DOMoveX(1250, 3f).SetDelay(delay + 0.12f);
        }
    }
}
