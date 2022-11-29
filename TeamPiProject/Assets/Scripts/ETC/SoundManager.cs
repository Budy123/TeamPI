using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD;
using FMODUnity;

public class SoundManager : SingleTone<SoundManager>
{
	[System.Serializable]
    public class SoundEventData
	{
		public string _name;
		public EventReference _soundEvent;
	}

	[System.Serializable]
	public class SoundEventDatas
	{
		public List<SoundEventData> _datas;

		public SoundEventData GetSoundEventData(string name)
		{
			for(int i = 0; i < _datas.Count; i++)
			{
				if (_datas[i]._name == name)
					return _datas[i];
			}
			return null;
		}
	}

	[System.Serializable]
	public class SoundEventEmitter
	{
		public StudioEventEmitter _emitter;
		public SoundEventData _curEvent;

		public void Play(SoundEventData data)
		{
			_emitter.EventReference = data._soundEvent;
			_emitter.Play();
		}

		public void Play()
		{
			_emitter.EventReference = _curEvent._soundEvent;
			_emitter.Play();
		}
	}

	[System.Serializable]
	public class SoundEventEmitters
	{
		public List<SoundEventEmitter> _eventEmitters;

		public SoundEventEmitter GetSoundEventData(string name)
		{
			for (int i = 0; i < _eventEmitters.Count; i++)
			{
				if (_eventEmitters[i]._curEvent._name == name)
					return _eventEmitters[i];
			}
			return null;
		}
	}
}
