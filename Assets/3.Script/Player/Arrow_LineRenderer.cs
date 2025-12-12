using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow_LineRenderer : MonoBehaviour {

	private Vector3 mouse_distance_Vector;

	//외부 컴포넌트
	private Transform parentTransform;
	private LineRenderer lineRenderer;
	private ArrowController arrowController;
	private PlayerController playerController;

	private void Awake() {
		transform.parent.TryGetComponent(out parentTransform);
		transform.TryGetComponent(out lineRenderer);
		transform.TryGetComponent(out arrowController);
		transform.parent.TryGetComponent(out playerController);

		lineRenderer.startWidth = 0.025f;

	}

	private void LateUpdate() {
		if (Input.GetMouseButton(0) || Input.GetMouseButton(1)) { mouseButton_on(); }

		mouse_distance_Vector = arrowController.get_mouse_distance_Vector;

		if (playerController.get_JumpCount == 0) {
			if (mouse_distance_Vector.magnitude < 0.15f) {
				mouse_distance_Vector = Vector3.zero;
				lineRenderer.enabled = false;
			}
			else if (mouse_distance_Vector.magnitude < 0.25f || arrowController.get_neverCancelled) {
				lineRenderer.enabled = true;
				lineRenderer.startColor = Color.red;
				lineRenderer.endColor = Color.red;
			}
			else {
				lineRenderer.enabled = true;
				lineRenderer.startColor = Color.white;
				lineRenderer.endColor = Color.white;
			}
		}
	}

	private void mouseButton_on() {
		lineRenderer.positionCount = 2;
		lineRenderer.SetPosition(0, parentTransform.position);
		lineRenderer.SetPosition(1, transform.position);
	}
}
