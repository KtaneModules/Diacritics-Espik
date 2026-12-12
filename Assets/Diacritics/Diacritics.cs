using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

class Language {
    public string Name { get; set; }
    public List<char> UpperLetters { get; set; }
    public List<char> LowerLetters { get; set; }
    public int LetterCount { get; set; }

    public Language(string name, List<char> upperLetters, List<char> lowerLetters) {
        Name = name;
        UpperLetters = upperLetters;
        LowerLetters = lowerLetters;
        LetterCount = 0;
    }
}

public class Diacritics : MonoBehaviour {
    // Module Info
    public KMAudio Audio;
    public KMBombInfo Bomb;
    public KMBombModule Module;

    public KMSelectable[] ScreenButtons;
    public TextMesh[] ScreenTexts;

    public Color[] AmbientColors;
    public Color[] CorrectColors;
    public Color[] StrikeColors;

    // Solving info
    private HashSet<char> allUpperLetters = new HashSet<char>();
    private HashSet<char> allLowerLetters = new HashSet<char>();
    private List<Language> languageList = new List<Language>();

    private char[] displayedLetters = new char[15];
    private int correctIndex = 0;
    private int ambientIndex = 0;
    private bool canPress = false;

    // Logging info
    private static int moduleIdCounter = 1;
    private int moduleId;


    // Ran as bomb loads
    private void Awake() {
        moduleId = moduleIdCounter++;

        for (var i = 0; i < ScreenButtons.Length; i++) {
            var j = i;
            ScreenButtons[i].OnInteract += delegate () {
                ScreenPress(j);
                return false;
            };
        }
	}

    // Start of the module
    private void Start() {
        InitLanguages();
        StartCoroutine(GeneratePuzzle());
    }

    // Initializes the languages
    private void InitLanguages() {
        languageList.Add(new Language("Catalan", new List<char>() { 'À', 'Ç', 'È', 'É', 'Í', 'Ï', 'Ò', 'Ó', 'Ú', 'Ü' }, new List<char>() { 'à', 'ç', 'è', 'é', 'í', 'ï', 'ò', 'ó', 'ú', 'ü' }));
        languageList.Add(new Language("Croatian", new List<char>() { 'Č', 'Ć', 'Đ', 'Š', 'Ž' }, new List<char>() { 'č', 'ć', 'đ', 'š', 'ž' }));
        languageList.Add(new Language("Czech", new List<char>() { 'Á', 'Č', 'Ď', 'É', 'Ě', 'Í', 'Ň', 'Ó', 'Ř', 'Š', 'Ť', 'Ú', 'Ů', 'Ý', 'Ž' }, new List<char>() { 'á', 'č', 'ď', 'é', 'ě', 'í', 'ň', 'ó', 'ř', 'š', 'ť', 'ú', 'ů', 'ý', 'ž' }));
        languageList.Add(new Language("Danish", new List<char>() { 'Å', 'Æ', 'Ø' }, new List<char>() { 'å', 'æ', 'ø' }));
        languageList.Add(new Language("Esperanto", new List<char>() { 'Ĉ', 'Ĝ', 'Ĥ', 'Ĵ', 'Ŝ', 'Ŭ' }, new List<char>() { 'ĉ', 'ĝ', 'ĥ', 'ĵ', 'ŝ', 'ŭ' }));
        languageList.Add(new Language("Estonian", new List<char>() { 'Ä', 'Õ', 'Ö', 'Š', 'Ü', 'Ž' }, new List<char>() { 'ä', 'õ', 'ö', 'š', 'ü', 'ž' }));
        languageList.Add(new Language("French", new List<char>() { 'À', 'Â', 'Æ', 'Ç', 'È', 'É', 'Ê', 'Ë', 'Î', 'Ï', 'Ô', 'Œ', 'Ù', 'Û', 'Ü' }, new List<char>() { 'à', 'â', 'æ', 'ç', 'è', 'é', 'ê', 'ë', 'î', 'ï', 'ô', 'œ', 'ù', 'û', 'ü' }));
        languageList.Add(new Language("German", new List<char>() { 'Ä', 'Ö', 'ẞ', 'Ü' }, new List<char>() { 'ä', 'ö', 'ß', 'ü' }));
        languageList.Add(new Language("Hungarian", new List<char>() { 'Á', 'É', 'Í', 'Ó', 'Ö', 'Ő', 'Ú', 'Ü', 'Ű' }, new List<char>() { 'á', 'é', 'í', 'ó', 'ö', 'ő', 'ú', 'ü', 'ű' }));
        languageList.Add(new Language("Icelandic", new List<char>() { 'Á', 'Æ', 'Đ', 'É', 'Í', 'Ó', 'Ö', 'Þ', 'Ú', 'Ý' }, new List<char>() { 'á', 'æ', 'ð', 'é', 'í', 'ó', 'ö', 'þ', 'ú', 'ý' }));
        languageList.Add(new Language("Latvian", new List<char>() { 'Ā', 'Č', 'Ē', 'Ģ', 'Ī', 'Ķ', 'Ļ', 'Ņ', 'Š', 'Ū', 'Ž' }, new List<char>() { 'ā', 'č', 'ē', 'ģ', 'ī', 'ķ', 'ļ', 'ņ', 'š', 'ū', 'ž' }));
        languageList.Add(new Language("Lithuanian", new List<char>() { 'Ą', 'Č', 'Ę', 'Ė', 'Į', 'Š', 'Ų', 'Ū', 'Ž' }, new List<char>() { 'ą', 'č', 'ę', 'ė', 'į', 'š', 'ų', 'ū', 'ž' }));
        languageList.Add(new Language("Polish", new List<char>() { 'Ą', 'Ć', 'Ę', 'Ł', 'Ń', 'Ó', 'Ś', 'Ź', 'Ż' }, new List<char>() { 'ą', 'ć', 'ę', 'ł', 'ń', 'ó', 'ś', 'ź', 'ż' }));
        languageList.Add(new Language("Portuguese", new List<char>() { 'À', 'Á', 'Â', 'Ã', 'Ç', 'É', 'Ê', 'Í', 'Ó', 'Ô', 'Õ', 'Ú' }, new List<char>() { 'à', 'á', 'â', 'ã', 'ç', 'é', 'ê', 'í', 'ó', 'ô', 'õ', 'ú' }));
        languageList.Add(new Language("Romanian", new List<char>() { 'Ă', 'Â', 'Î', 'Ș', 'Ț' }, new List<char>() { 'ă', 'â', 'î', 'ș', 'ț' }));
        languageList.Add(new Language("Spanish", new List<char>() { 'Á', 'É', 'Í', 'Ñ', 'Ó', 'Ú', 'Ü' }, new List<char>() { 'á', 'é', 'í', 'ñ', 'ó', 'ú', 'ü' }));
        languageList.Add(new Language("Swedish", new List<char>() { 'Å', 'Ä', 'Ö' }, new List<char>() { 'å', 'ä', 'ö' }));
        languageList.Add(new Language("Turkish", new List<char>() { 'Ç', 'Ğ', 'İ', 'Ö', 'Ş', 'Ü' }, new List<char>() { 'ç', 'ğ', 'ı', 'ö', 'ş', 'ü' }));

        foreach (var lang in languageList) {
            foreach (var letter in lang.UpperLetters)
                allUpperLetters.Add(letter);

            foreach (var letter in lang.LowerLetters)
                allLowerLetters.Add(letter);
        }
    }


    // Generates the puzzle
    private IEnumerator GeneratePuzzle() {
        // Resets the module
        var displayOrder = Enumerable.Range(0, 15).ToArray().Shuffle();
        for (var i = 0; i < displayOrder.Length; i++) {
            StartCoroutine(FadeLetter(displayOrder[i], false));
            yield return new WaitForSeconds(UnityEngine.Random.Range(0.0f, 1.0f / 15.0f));
        }

        yield return new WaitForSeconds(0.5f);

        foreach (var screen in ScreenTexts)
            screen.text = "";

        // Picks the letter style and color
        var inCaps = UnityEngine.Random.Range(0, 2) == 1;

        ambientIndex = UnityEngine.Random.Range(0, AmbientColors.Length);
        foreach (var screen in ScreenTexts)
            screen.color = ConvertColor(AmbientColors[ambientIndex], 0.0f);

        // Picks the language with one letter
        var chosenLanguage = languageList.PickRandom();
        var decoyLetters = (inCaps ? allUpperLetters : allLowerLetters).Except(inCaps ? chosenLanguage.UpperLetters : chosenLanguage.LowerLetters).ToArray();

        // Picks the letters
        bool validPuzzle = false;
        while (!validPuzzle) {
            decoyLetters.Shuffle();
            var correctLetter = (inCaps ? chosenLanguage.UpperLetters : chosenLanguage.LowerLetters).PickRandom();
            displayedLetters[0] = correctLetter;

            for (var i = 1; i < displayedLetters.Length; i++)
                displayedLetters[i] = decoyLetters[i - 1];

            displayedLetters.Shuffle();

            foreach (var lang in languageList) {
                lang.LetterCount = 0;

                foreach (var letter in displayedLetters)
                    if ((inCaps ? lang.UpperLetters : lang.LowerLetters).Contains(letter))
                        lang.LetterCount++;
            }

            // Checks if the puzzle is valid
            var oneRepCount = 0;

            foreach (var lang in languageList)
                if (lang.LetterCount == 1)
                    oneRepCount++;

            if (oneRepCount == 1) {
                for (var i = 0; i < displayedLetters.Length; i++)
                    if ((inCaps ? chosenLanguage.UpperLetters : chosenLanguage.LowerLetters).Contains(displayedLetters[i])) {
                        correctIndex = i;
                        break;
                    }

                validPuzzle = true;
            }
        }

        // Logs the letters and solution
        Debug.LogFormat("[Diacritics #{0}] The displayed letters are: {1}", moduleId, displayedLetters.Join(" "));

        Debug.LogFormat("[Diacritics #{0}] Languages featured on the module:", moduleId);
        foreach (var lang in languageList) {
            if (lang.LetterCount > 0) {
                var foundLetters = new List<char>();

                foreach (var letter in inCaps ? lang.UpperLetters : lang.LowerLetters)
                    if (displayedLetters.Contains(letter))
                        foundLetters.Add(letter);

                Debug.LogFormat("[Diacritics #{0}] {1}: {2}", moduleId, lang.Name, foundLetters.Join(" "));
            }
        }

        Debug.LogFormat("[Diacritics #{0}] The correct letter is: {1}", moduleId, displayedLetters[correctIndex]);

        // Displays the letters
        for (var i = 0; i < ScreenTexts.Length; i++)
            ScreenTexts[i].text = displayedLetters[i].ToString();

        displayOrder.Shuffle();
        for (var i = 0; i < displayOrder.Length; i++) {
            StartCoroutine(FlickerLetter(displayOrder[i], i == 14));
            yield return new WaitForSeconds(UnityEngine.Random.Range(0.1f, 0.3f));
        }
    }


    // Flickers letters on the screens
    private IEnumerator FlickerLetter(int index, bool canPressAfter) {
        Audio.PlaySoundAtTransform("DiacriticsText", transform);

        ScreenTexts[index].color = ConvertColor(ScreenTexts[index].color, 0.6f);
        yield return new WaitForSeconds(0.1f);

        ScreenTexts[index].color = ConvertColor(ScreenTexts[index].color, 0.0f);
        yield return new WaitForSeconds(0.1f);

        ScreenTexts[index].color = ConvertColor(ScreenTexts[index].color, 0.8f);
        yield return new WaitForSeconds(0.1f);

        ScreenTexts[index].color = ConvertColor(ScreenTexts[index].color, 0.0f);
        yield return new WaitForSeconds(0.1f);

        ScreenTexts[index].color = ConvertColor(ScreenTexts[index].color, 1.0f);

        canPress = canPressAfter;
    }

    // Fades letters on the screens
    private IEnumerator FadeLetter(int index, bool direction) {
        if (direction)
            for (var i = 0.2f; i <= 1.0f; i += 0.2f) {
                ScreenTexts[index].color = ConvertColor(ScreenTexts[index].color, i);
                yield return new WaitForSeconds(0.1f);
            }

        else
            for (var i = 0.8f; i >= 0.0f; i -= 0.2f) {
                ScreenTexts[index].color = ConvertColor(ScreenTexts[index].color, i);
                yield return new WaitForSeconds(0.1f);
            }
    }

    // Converts a display color
    private Color ConvertColor(Color color, float a) {
        return new Color(color.r, color.g, color.b, a);
    }


    // Screen press
    private void ScreenPress(int index) {
        Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, gameObject.transform);
        ScreenButtons[index].AddInteractionPunch(0.5f);

        if (canPress) {
            canPress = false;
            Debug.LogFormat("[Diacritics #{0}] You pressed: {1}", moduleId, displayedLetters[index]);

            if (index == correctIndex)
                StartCoroutine(ModuleSolve());

            else
                StartCoroutine(ModuleStrike(index));
        }
    }

    // Module strikes
    private IEnumerator ModuleStrike(int index) {
        Audio.PlaySoundAtTransform("DiacriticsStrike", transform);

        ScreenTexts[correctIndex].color = CorrectColors[0];
        for (var i = 0; i < 30; i++) {
            ScreenTexts[index].color = StrikeColors[i % 4];
            yield return new WaitForSeconds(1.0f / 30.0f);
        }

        ScreenTexts[index].color = StrikeColors[4];
        yield return new WaitForSeconds(1.0f);

        Debug.LogFormat("[Diacritics #{0}] That was wrong! You got a strike!", moduleId);
        GetComponent<KMBombModule>().HandleStrike();
        StartCoroutine(GeneratePuzzle());
    }

    // Module solves
    private IEnumerator ModuleSolve() {
        Audio.PlaySoundAtTransform("DiacriticsSolve", transform);

        for (var i = 0; i < 10; i++) {
            ScreenTexts[correctIndex].color = CorrectColors[i % 2];
            yield return new WaitForSeconds(0.1f);
        }

        ScreenTexts[correctIndex].color = CorrectColors[0];
        Debug.LogFormat("[Diacritics #{0}] That was correct! Module solved!", moduleId);
        GetComponent<KMBombModule>().HandlePass();

        // Solve animation
        StartCoroutine(FadeLetter(0, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(1, false));
        StartCoroutine(FadeLetter(3, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(2, false));
        StartCoroutine(FadeLetter(4, false));
        StartCoroutine(FadeLetter(7, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(5, false));
        StartCoroutine(FadeLetter(8, false));
        StartCoroutine(FadeLetter(11, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(6, false));
        StartCoroutine(FadeLetter(9, false));
        StartCoroutine(FadeLetter(12, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(10, false));
        StartCoroutine(FadeLetter(13, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(14, false));
        yield return new WaitForSeconds(0.5f);

        foreach (var screen in ScreenTexts) {
            screen.text = "";
            screen.color = ConvertColor(CorrectColors[0], 0.0f);
        }

        ScreenTexts[3].text = "G";
        ScreenTexts[4].text = "O";
        ScreenTexts[5].text = "O";
        ScreenTexts[6].text = "D";
        ScreenTexts[7].text = "J";
        ScreenTexts[8].text = "O";
        ScreenTexts[9].text = "B";
        ScreenTexts[10].text = "!";

        StartCoroutine(FadeLetter(3, true));
        StartCoroutine(FadeLetter(7, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(4, true));
        StartCoroutine(FadeLetter(8, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(5, true));
        StartCoroutine(FadeLetter(9, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(6, true));
        StartCoroutine(FadeLetter(10, true));
        yield return new WaitForSeconds(2.5f);

        StartCoroutine(FadeLetter(3, false));
        StartCoroutine(FadeLetter(7, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(4, false));
        StartCoroutine(FadeLetter(8, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(5, false));
        StartCoroutine(FadeLetter(9, false));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(6, false));
        StartCoroutine(FadeLetter(10, false));
        yield return new WaitForSeconds(0.5f);

        for (var i = 0; i < ScreenTexts.Length; i++) {
            ScreenTexts[i].text = "";
            ScreenTexts[i].color = i == correctIndex ? ConvertColor(CorrectColors[0], 0.0f) : ConvertColor(AmbientColors[ambientIndex], 0.0f);
            ScreenTexts[i].text = displayedLetters[i].ToString();
        }

        StartCoroutine(FadeLetter(0, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(1, true));
        StartCoroutine(FadeLetter(3, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(2, true));
        StartCoroutine(FadeLetter(4, true));
        StartCoroutine(FadeLetter(7, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(5, true));
        StartCoroutine(FadeLetter(8, true));
        StartCoroutine(FadeLetter(11, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(6, true));
        StartCoroutine(FadeLetter(9, true));
        StartCoroutine(FadeLetter(12, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(10, true));
        StartCoroutine(FadeLetter(13, true));
        yield return new WaitForSeconds(0.1f);

        StartCoroutine(FadeLetter(14, true));
    }
}