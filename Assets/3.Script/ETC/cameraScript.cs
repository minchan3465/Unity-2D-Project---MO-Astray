using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cameraScript : MonoBehaviour
{
	private bool mo_deadShake = false;

	[SerializeField] private GameObject player;
	private PlayerController PC;

	private void LateUpdate() {
		//Lerp를 사용하여 카메라가 부드럽게 이동하는 것을 활용.
		if(!mo_deadShake) {
			transform.position = Vector3.Lerp(transform.position, player.transform.position, 1f);
		}

		transform.position = new Vector3(
			Mathf.Clamp(transform.position.x, player.transform.position.x - 1f, player.transform.position.x + 1f),
			Mathf.Clamp(transform.position.y, player.transform.position.y - 1f, player.transform.position.y + 1f),
			-10f
			);
	}

	public void shakeCamera() {
		StartCoroutine("shakeCam");
	}

	private IEnumerator shakeCam() {
		mo_deadShake = true;
		float timer = 0.5f;
		WaitForSeconds wfs = new WaitForSeconds(0.01f);
		while (timer > 0f) {
			transform.position = player.transform.position;
			transform.position += (Vector3)UnityEngine.Random.insideUnitCircle * timer * 0.2f;
			timer -= 0.01f;
			yield return wfs;
		}
		mo_deadShake = false;
		yield return null;
	}
}
