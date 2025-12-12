using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollisionCheck : MonoBehaviour
{
	[SerializeField]public bool on = false;

	private void OnTriggerEnter2D(Collider2D collision) {
		if (collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) {
			on = true;
		}
	}
	private void OnTriggerExit2D(Collider2D collision) {
		if (collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) {
			on = false;
		}
	}
}
