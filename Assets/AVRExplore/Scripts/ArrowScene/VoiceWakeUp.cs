using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class VoiceWakeUp : MonoBehaviour
{
    public ConfidenceLevel level = ConfidenceLevel.Medium;//语音触发等级可信度
    public string[] keyWords;

    private PhraseRecognizer phraseRecognizer;

    private void Awake()
    {
        phraseRecognizer = new KeywordRecognizer(keyWords, level);
        phraseRecognizer.OnPhraseRecognized += PhraseRecognizer_OnPhraseRecognized;
        phraseRecognizer.Start();
    }

    private void PhraseRecognizer_OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        print(args.text);
        if (ClassificationManager.Instance.canStart)
        {
            if (args.text == keyWords[0])
            {
                ClassificationManager.Instance.StartGame();
                ClassificationManager.Instance.canStart = false;
            }
        }
        if (args.text == keyWords[1])
        {
            ClassificationManager.Instance.QuitGame();
        }
    }

    private void OnDestroy()
    {
        phraseRecognizer.Dispose();
    }
}