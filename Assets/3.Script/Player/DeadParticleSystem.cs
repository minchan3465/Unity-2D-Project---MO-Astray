using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadParticleSystem : MonoBehaviour
{
	private int particle_count = 6;

	[SerializeField] private ParticleSystem deadParticle0;
	[SerializeField] private ParticleSystem deadParticle1;
	[SerializeField] private ParticleSystem deadParticle2;
	[SerializeField] private ParticleSystem deadParticle3;
	[SerializeField] private ParticleSystem deadParticle4;
	[SerializeField] private ParticleSystem deadParticle5;

	private ParticleSystem[] particleSystems;

	private void Awake() {
		particleSystems = new ParticleSystem[particle_count];

		particleSystems[0] = deadParticle0;
		particleSystems[1] = deadParticle1;
		particleSystems[2] = deadParticle2;
		particleSystems[3] = deadParticle3;
		particleSystems[4] = deadParticle4;
		particleSystems[5] = deadParticle5;
	}

	public void deadParticle() {
		for(int i =0; i< particle_count; i++) {
			particleSystems[i].Emit(1);
		}
	}
}
