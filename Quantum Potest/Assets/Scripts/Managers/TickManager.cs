using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TickManager : Singleton<TickManager> {
    [SerializeField] int tickRate;

    List<Excitable> _excitables;
    List<Photon> _photons;

    float _startTime;

    protected override void Awake() {
        base.Awake();

        _excitables = new();
        _photons = new();
    }

	private void Start() {
        StartCoroutine(Tick());
	}

	void TickPhotons(float dt) {
        foreach (Photon photon in _photons) {
            photon.Move(dt);
        }
    }

    IEnumerator Tick() {
        while (true) {
            _startTime = Time.time;
            yield return new WaitForSeconds(1f / tickRate);

            TickPhotons(Time.time - _startTime);
        }
    }

    public void Subscribe(Excitable excitable) {
        _excitables.Add(excitable);
    }

    public void Unsubscribe(Excitable excitable) {
        _excitables.Remove(excitable);
    }

    public void Subscribe(Photon photon) {
        _photons.Add(photon);
    }

    public void Unsubscribe(Photon photon) {
        _photons.Remove(photon);
    }
}
