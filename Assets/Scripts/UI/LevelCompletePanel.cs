using AssetKits.ParticleImage;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Shared scene-authored winning panel. Replay keeps progress; Next invokes the mode's original Back navigation.</summary>
public sealed class LevelCompletePanel : MonoBehaviour
{
    [System.Serializable]
    public sealed class Piece
    {
        public RectTransform target;
        public CanvasGroup group;
        [Min(0)] public float delay;
        [Min(.01f)] public float duration = .3f;
        public Vector2 offset;
        [Range(.7f, 1f)] public float scale = .96f;
        public float rotation;
        public Ease ease = Ease.OutCubic;
        [System.NonSerialized] public Vector2 restPosition;
        [System.NonSerialized] public Vector3 restScale;
        [System.NonSerialized] public Quaternion restRotation;
    }

    [SerializeField] LevelCompleteArtwork artwork;
    [SerializeField] RectTransform card;
    [SerializeField] CanvasGroup panelGroup, cardGroup;
    [SerializeField] ParticleImage confetti;
    [SerializeField, Min(.05f)] float openingDuration = .35f;
    [SerializeField, Min(.05f)] float closingDuration = .22f;
    [SerializeField, Range(.8f, 1f)] float openingScale = .96f;
    [Header("Premium motion")]
    [SerializeField] bool animate = true;
    [SerializeField] Piece[] pieces = System.Array.Empty<Piece>();
    [SerializeField] RectTransform replayButton, nextButton, closeButton;
    [SerializeField, Min(0)] float openingRise = 18f;
    [SerializeField, Min(0)] float closingDrop = 10f;
    [SerializeField, Range(.9f, 1f)] float closingScale = .98f;
    [SerializeField, Min(0)] float reverseStagger = .025f;
    [SerializeField, Range(0, 1.5f)] float overshoot = .65f;
    [SerializeField] Ease openingEase = Ease.OutCubic, closingEase = Ease.InCubic;
    [Header("Tap feedback")]
    [SerializeField] bool clickFeedback = true;
    [SerializeField, Range(.85f, 1f)] float pressScale = .95f;
    [SerializeField, Range(1f, 1.08f)] float releaseScale = 1.02f;
    [SerializeField, Min(.01f)] float pressDuration = .065f, releaseDuration = .105f;
    LevelCompleteEntry source;
    Sequence transition;
    Vector3 restScale;
    Vector2 restPosition;
    bool initialized;
    enum Phase { Hidden, Opening, Ready, Returning, Selecting }
    Phase phase;
    public bool IsOpen => gameObject.activeSelf;
    void Initialize()
    {
        if (initialized) return;
        restScale = card.localScale; restPosition = card.anchoredPosition;
        foreach (var piece in pieces)
        {
            if (piece == null || piece.target == null) continue;
            piece.restPosition = piece.target.anchoredPosition;
            piece.restScale = piece.target.localScale;
            piece.restRotation = piece.target.localRotation;
        }
        initialized = true;
    }
    void Restore()
    {
        if (!initialized) return;
        card.localScale = restScale; card.anchoredPosition = restPosition;
        foreach (var piece in pieces)
        {
            if (piece == null || piece.target == null) continue;
            piece.target.anchoredPosition = piece.restPosition;
            piece.target.localScale = piece.restScale; piece.target.localRotation = piece.restRotation;
            if (piece.group != null) piece.group.alpha = 1;
        }
    }
    void Kill() { transition?.Kill(); transition = null; }
    public void Show(LevelCompleteEntry owner)
    {
        if (source != null || !owner.CanOpen) return;
        Initialize(); Kill(); Restore(); source = owner; phase = Phase.Opening; owner.SetBlocked(true);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        gameObject.SetActive(true); panelGroup.alpha = 1; panelGroup.blocksRaycasts = true; panelGroup.interactable = false;
        // Fit the live artwork at its authored rest pose before animating the outer slot uniformly.
        artwork.Display(owner); cardGroup.alpha = 0;
        if (confetti != null) { confetti.Stop(true); confetti.Play(); }
        if (!animate) { Ready(); return; }
        card.localScale = restScale * openingScale;
        card.anchoredPosition = restPosition + Vector2.down * openingRise;
        transition = DOTween.Sequence().SetAutoKill(true).SetUpdate(true).SetId(this);
        transition.Insert(0, card.DOScale(restScale, openingDuration).SetEase(openingEase, overshoot));
        transition.Insert(0, card.DOAnchorPos(restPosition, openingDuration).SetEase(openingEase, overshoot));
        transition.Insert(0, cardGroup.DOFade(1, openingDuration).SetEase(Ease.OutCubic));
        foreach (var piece in pieces)
        {
            if (piece == null || piece.target == null) continue;
            piece.target.anchoredPosition = piece.restPosition + piece.offset;
            piece.target.localScale = piece.restScale * piece.scale;
            piece.target.localRotation = piece.restRotation * Quaternion.Euler(0, 0, piece.rotation);
            if (piece.group != null)
            {
                piece.group.alpha = 0;
                transition.Insert(piece.delay, piece.group.DOFade(1, piece.duration).SetEase(Ease.OutCubic));
            }
            transition.Insert(piece.delay, piece.target.DOAnchorPos(piece.restPosition, piece.duration).SetEase(piece.ease, overshoot));
            transition.Insert(piece.delay, piece.target.DOScale(piece.restScale, piece.duration).SetEase(piece.ease, overshoot));
            if (piece.rotation != 0)
                transition.Insert(piece.delay, piece.target.DOLocalRotateQuaternion(piece.restRotation, piece.duration).SetEase(piece.ease, overshoot));
        }
        transition.OnComplete(Ready);
    }
    void Ready()
    {
        transition = null; Restore(); cardGroup.alpha = 1;
        phase = Phase.Ready; panelGroup.interactable = true;
    }
    public void Replay() => BeginClose(false, replayButton);
    public void Close() => BeginClose(false, closeButton);
    public void Next() => BeginClose(true, nextButton);
    void BeginClose(bool selecting, RectTransform button)
    {
        if (phase != Phase.Ready || (selecting && source == null)) return;
        Kill(); phase = selecting ? Phase.Selecting : Phase.Returning;
        panelGroup.interactable = false;
        if (confetti != null) confetti.Stop(true);
        if (!animate) { FinishExit(); return; }
        transition = DOTween.Sequence().SetAutoKill(true).SetUpdate(true).SetId(this);
        if (clickFeedback && button != null)
        {
            foreach (var piece in pieces)
            {
                if (piece == null || piece.target != button) continue;
                transition.Append(button.DOScale(piece.restScale * pressScale, pressDuration).SetEase(Ease.InOutQuad));
                transition.Append(button.DOScale(piece.restScale * releaseScale, releaseDuration).SetEase(Ease.OutCubic));
                break;
            }
        }
        float start = transition.Duration();
        float duration = closingDuration + Mathf.Max(0, pieces.Length - 1) * reverseStagger;
        transition.Insert(start, card.DOAnchorPos(restPosition + Vector2.down * closingDrop, duration).SetEase(closingEase));
        transition.Insert(start, card.DOScale(restScale * closingScale, duration).SetEase(closingEase));
        transition.Insert(start, cardGroup.DOFade(0, duration).SetEase(closingEase));
        if (!selecting) transition.Insert(start, panelGroup.DOFade(0, duration).SetEase(closingEase));
        for (int i = pieces.Length - 1; i >= 0; i--)
        {
            var piece = pieces[i]; if (piece == null || piece.target == null) continue;
            float at = start + (pieces.Length - 1 - i) * reverseStagger;
            transition.Insert(at, piece.target.DOAnchorPos(piece.restPosition + piece.offset * .4f, closingDuration).SetEase(closingEase));
            transition.Insert(at, piece.target.DOScale(piece.restScale * .97f, closingDuration).SetEase(closingEase));
            if (piece.group != null) transition.Insert(at, piece.group.DOFade(0, closingDuration).SetEase(closingEase));
        }
        transition.OnComplete(() => { transition = null; FinishExit(); });
    }
    void FinishExit()
    {
        // The source may release its live texture during navigation. Hide its preview first.
        cardGroup.alpha = 0;
        if (phase == Phase.Selecting && source != null) source.SelectPicture();
        else Hide();
    }
    public void SourceHidden(LevelCompleteEntry owner)
    {
        if (source != owner) return;
        source = null;
        if (phase == Phase.Selecting) { cardGroup.alpha = 0; FadeAway(); } else Hide();
    }
    void FadeAway()
    {
        Kill();
        if (!animate) { Hide(); return; }
        transition = DOTween.Sequence().SetAutoKill(true).SetUpdate(true).SetId(this)
            .Join(panelGroup.DOFade(0, closingDuration).SetEase(Ease.InCubic))
            .OnComplete(() => { transition = null; Hide(); });
    }
    void Hide() { gameObject.SetActive(false); }
    void OnDisable()
    {
        Kill(); phase = Phase.Hidden;
        if (confetti != null) confetti.Stop(true);
        var owner = source; source = null;
        if (owner != null && owner.isActiveAndEnabled) owner.SetBlocked(false);
        Restore();
        panelGroup.alpha = 1; cardGroup.alpha = 1; artwork.Clear();
    }
    void OnDestroy() { Kill(); }
}

