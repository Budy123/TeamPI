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
}
