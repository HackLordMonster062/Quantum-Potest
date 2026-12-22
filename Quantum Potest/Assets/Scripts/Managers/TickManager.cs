using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TickManager : Singleton<TickManager> {
    [SerializeField] int tickRate;

    public int Tick { get; private set; }

    List<Excitable> _excitables;
    List<Photon> _photons;
    List<ITickable> _tickables;

    float _acc;

    protected override void Awake() {
        base.Awake();

        _excitables = new();
        _photons = new();
        _tickables = new();
    }

	private void FixedUpdate() {
        _acc += Time.fixedDeltaTime;

		while (_acc >= 1f / tickRate) {
            Tick++;

            TickGeneric(1f / tickRate);
			TickExcitables(1f / tickRate);
			TickPhotons(1f / tickRate);

            _acc -= 1f / tickRate; 
		}
	}

	void TickPhotons(float dt) {
        foreach (Photon photon in _photons) {
            photon.Move(dt);
        }
    }

    void TickExcitables(float dt) {
        foreach (Excitable excitable in _excitables) {
            excitable.Tick(dt);
        }
    }

    void TickGeneric(float dt) {
        foreach (ITickable tickable in _tickables) {
            tickable.Tick(dt);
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

    public void Subscribe(ITickable tickable) {
        _tickables.Add(tickable);
    }

    public void Unsubscribe(ITickable tickable) {
        _tickables.Remove(tickable);
    }
}
