using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FadeController : MonoBehaviour
{
	private float fadeCount;
	private Image image;
	private WaitForSeconds wfs = new WaitForSeconds(0.01f);

	private void Awake() {
		transform.TryGetComponent(out image);
	}

	public void fadeInUI() { 
		StopCoroutine("fadeIn");
		StopCoroutine("fadeOut");
		StartCoroutine("fadeIn"); 
	}
	public void fadeOutUI() { 
		StartCoroutine("fadeOut"); 
	}

	private IEnumerator fadeIn() {
		fadeCount = 0f;
		Color color = image.color;

		while(fadeCount < 0.5f) {
			//fade in
			fadeCount += 0.01f;
			color.a += 0.02f;
			image.color = color;
			yield return wfs;
		}
		yield return null;
	}
	private IEnumerator fadeOut() {
		fadeCount = 0f;
		Color color = image.color;

		while (fadeCount < 0.5f) {
			//fade out
			fadeCount += 0.01f;
			color.a -= 0.02f;
			image.color = color;
			yield return wfs;
		}
		yield return null;
	}
}
