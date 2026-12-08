using System;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
	[Serializable]
	private class AnimationInfo
	{
		public string name = string.Empty;

		public Animation animation;

		public float crossFadeTime;
	}

	[Serializable]
	private class AnimationState
	{
		public string name = string.Empty;

		public ParticleSystem[] particleSystems;

		public AnimationInfo[] animations;
	}

	[Serializable]
	private class TestKey
	{
		public string animationName = string.Empty;

		public KeyCode key;
	}

	[SerializeField]
	private SpriteAnimation m_spriteAnimation;

	[SerializeField]
	private AnimationState[] m_states;

	[SerializeField]
	private TestKey[] m_testKeys;

	private AnimationState m_currentState;

	private void Update()
	{
	}

	private AnimationState FindAnimation(string name)
	{
		AnimationState[] states = m_states;
		foreach (AnimationState animationState in states)
		{
			if (animationState.name == name)
			{
				return animationState;
			}
		}
		return null;
	}

	public void Play(string name)
	{
		if ((bool)m_spriteAnimation)
		{
			m_spriteAnimation.onPlay = OnPlay;
			m_spriteAnimation.Play(name);
		}
		else
		{
			OnPlay(name);
		}
	}

	private void OnPlay(string name)
	{
		AnimationState animationState = FindAnimation(name);
		if ((bool)m_spriteAnimation)
		{
			SpriteAnimation spriteAnimation = m_spriteAnimation;
			spriteAnimation.onPlay = (SpriteAnimation.OnPlay)Delegate.Remove(spriteAnimation.onPlay, new SpriteAnimation.OnPlay(OnPlay));
		}
		if (m_currentState != null)
		{
			ParticleSystem[] particleSystems = m_currentState.particleSystems;
			foreach (ParticleSystem particleSystem in particleSystems)
			{
				particleSystem.Stop();
			}
			AnimationInfo[] animations = m_currentState.animations;
			foreach (AnimationInfo animationInfo in animations)
			{
				bool flag = true;
				AnimationInfo[] animations2 = animationState.animations;
				foreach (AnimationInfo animationInfo2 in animations2)
				{
					if (animationInfo2.animation.gameObject == animationInfo.animation.gameObject)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					animationInfo.animation.Stop();
				}
			}
		}
		ParticleSystem[] particleSystems2 = animationState.particleSystems;
		foreach (ParticleSystem particleSystem2 in particleSystems2)
		{
			particleSystem2.Play();
		}
		AnimationInfo[] animations3 = animationState.animations;
		foreach (AnimationInfo animationInfo3 in animations3)
		{
			animationInfo3.animation.CrossFade(animationInfo3.name, animationInfo3.crossFadeTime);
		}
		m_currentState = animationState;
	}
}
