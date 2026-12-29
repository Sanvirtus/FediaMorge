// Fedia Morge — https://github.com/Sanvirtus/FediaMorge
// Copyright (C) 2026 Sanvirtus
// SPDX-License-Identifier: MIT

using System.Numerics;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Hosting;

namespace FediaMorge.App.Helpers.Music;

/// <summary>Turns an element slowly around its center while music plays, like a record on a turntable.</summary>
public sealed class CoverSpinner
{
    private const string RotationProperty = "RotationAngleInDegrees";
    private const float FullTurnDegrees = 360;
    private static readonly TimeSpan TurnDuration = TimeSpan.FromSeconds(24);

    private readonly FrameworkElement _element;
    private bool _isEnabled;
    private bool _isPlaying;
    private bool _isStarted;

    /// <summary>Creates a spinner for <paramref name="element" /> (not spinning yet).</summary>
    public CoverSpinner(FrameworkElement element)
    {
        _element = element;
        element.SizeChanged += (_, _) => UpdateCenter();
        element.Loaded += (_, _) => Update(); // the skin may be applied before the cover is on screen
    }

    /// <summary>Whether the skin wants the cover to spin.</summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            _isEnabled = value;
            Update();
        }
    }

    /// <summary>Spins only while music plays; pausing keeps the current angle.</summary>
    public bool IsPlaying
    {
        get => _isPlaying;
        set
        {
            _isPlaying = value;
            Update();
        }
    }

    private Visual ElementVisual => ElementCompositionPreview.GetElementVisual(_element);

    /// <summary>
    ///     Touches the composition visual only when there is something to change and the element is still on screen:
    ///     playback stops while the app shuts down, and a visual of a closed window must not be used then.
    /// </summary>
    private void Update()
    {
        if (_element.XamlRoot is null || (!_isEnabled && !_isStarted)) return;
        var visual = ElementVisual;
        if (!_isEnabled)
        {
            visual.StopAnimation(RotationProperty);
            visual.RotationAngleInDegrees = 0;
            _isStarted = false;
            return;
        }

        if (!_isStarted) Start(visual);
        var controller = visual.TryGetAnimationController(RotationProperty);
        if (_isPlaying) controller?.Resume();
        else controller?.Pause();
    }

    private void Start(Visual visual)
    {
        _isStarted = true;
        UpdateCenter();
        var turn = visual.Compositor.CreateScalarKeyFrameAnimation();
        var linear = visual.Compositor.CreateLinearEasingFunction();
        turn.InsertKeyFrame(0, 0, linear);
        turn.InsertKeyFrame(1, FullTurnDegrees, linear);
        turn.Duration = TurnDuration;
        turn.IterationBehavior = AnimationIterationBehavior.Forever;
        visual.StartAnimation(RotationProperty, turn);
    }

    private void UpdateCenter()
    {
        if (_isStarted)
        {
            ElementVisual.CenterPoint =
                new Vector3((float)_element.ActualWidth / 2, (float)_element.ActualHeight / 2, 0);
        }
    }
}
