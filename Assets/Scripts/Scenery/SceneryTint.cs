using System;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Blends the distant scenery and screen effects between day and night. The 2D lights only reach the ground.
/// </summary>
public class SceneryTint : MonoBehaviour
{
    [Serializable]
    public struct TintedSprite
    {
        public SpriteRenderer sprite;
        public Color day;
        public Color night;
    }

    public DayNightCycleManager dayNight;
    public TintedSprite[] sprites;
    public Volume nightVolume; // Screen effects that fade in at night
    public ParticleSystem[] nightParticles; // Such as fireflies
    public ParticleSystem[] dayParticles; // Such as pollen

    private void LateUpdate()
    {
        float night = dayNight.NightAmount;

        foreach (TintedSprite entry in sprites)
        {
            entry.sprite.color = Color.Lerp(entry.day, entry.night, night);
        }

        nightVolume.weight = night;
        SetEmitting(nightParticles, night > 0.5f);
        SetEmitting(dayParticles, night < 0.5f);
    }

    private static void SetEmitting(ParticleSystem[] systems, bool shouldEmit)
    {
        foreach (ParticleSystem system in systems)
        {
            if (system.isEmitting == shouldEmit) continue;

            if (shouldEmit) system.Play();
            else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
