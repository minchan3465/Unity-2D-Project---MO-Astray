using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
	#region 변수들
	public enum JumpType {
		nothing,
		waek,
		strong
	}
	[SerializeField] private JumpType jump;
	
	public JumpType get_jump_type => jump;

	private float player_move_speed = 1.5f;
	private float player_down_speed = 0.4f;
	private float jump_type_speed;
	private float jumpType_waek_speed = 10f;
	private float jumpType_strong_speed = 12f;
	private float velocity_x = 0f;
	private float velocity_y = 0f;

	private Vector3 mo_respawn_pos;

	private float StaminaFloat = 2f;
	private float airStamina;

	private bool acting = false;
	private bool sliding = false;
	private bool rushing = false;

	private bool jumpCancelled = false;
	private int JumpCount;
	private bool neverCancelled = false;

	public bool get_isActing => acting;
	public bool get_isSliding => sliding;
	public bool get_isRushing => rushing;
	public bool get_JumpCancelled => jumpCancelled;
	public int get_JumpCount => JumpCount;
	public float get_airStamina => airStamina;

	//진짜 예외용 (강점프 충돌시 바람 이펙트) << 애니메이션과 상호작용하기 위해선...
	public bool rush_hit_platform = false;

	//외부 오브젝트
	[SerializeField] private GameObject firstArrow;
	[SerializeField] private GameObject twiceArrow;
	private ArrowController firstArrowController;
	private ArrowController twiceArrowController;
	private GameObject currentArrow;
	private ArrowController currentArrowController;
	public ArrowController get_currnetArrowController => currentArrowController;

	//PC = PlayerCollsion
	[SerializeField] private GameObject PC_left_down;
	[SerializeField] private GameObject PC_right_down;

	//PCC PlayerCollision
	private PlayerCollisionCheck PCC_left_down;
	private PlayerCollisionCheck PCC_right_down;

	//컴포넌트
	private Rigidbody2D rigid2D;
	private PlayerJumpController playerJumpController;
	private PlayerColliderCalculator PCC;

	//카메라 컴포넌트
	[SerializeField] private Camera camera;
	private cameraScript camScript;
	#endregion

	private void Awake() {
		gameObject.TryGetComponent(out rigid2D);
		gameObject.TryGetComponent(out playerJumpController);
		transform.TryGetComponent(out PCC);

		firstArrow.TryGetComponent(out firstArrowController);
		twiceArrow.TryGetComponent(out twiceArrowController);
		firstArrow.SetActive(false);
		twiceArrow.SetActive(false);

		PC_left_down.TryGetComponent(out PCC_left_down);
		PC_right_down.TryGetComponent(out PCC_right_down);

		camera.TryGetComponent(out camScript);

		airStamina = StaminaFloat;
	}

	//플레이어가 누르는 상호작용
	//A, D = 좌우로 움직임
	//좌클릭, 우클릭 키다운 = 방향 조정...
	//좌클릭, 우클릭 키업 = 발사!
	private void Update() {
		if (Input.GetKeyDown(KeyCode.R)) {
			transform.position = new Vector2(-1.6f, 0f);
		}

		//떨어지는 모션에는 아무런 행동 x
		acting = PCC.get_isActing;
		if (acting || rushing) { return; }

		//플레이어가 플랫폼 위에 있을때 좌우 무빙 가능
		//플랫폼 위가 아닐 경우, 하좌우에 있을 때는 즉시 드랍
		switch (PCC.get_position) {
			case PlayerColliderCalculator.position_type.air:
				break;
			case PlayerColliderCalculator.position_type.platform_up:
				if (Input.GetKey(KeyCode.A)) { Movement(-1f, 0f); }
				if (Input.GetKey(KeyCode.D)) { Movement(1f, 0f); }
				break;
			case PlayerColliderCalculator.position_type.platform_right:
				if (Input.GetKeyDown(KeyCode.W)) { StopCoroutine("stickStamina_lost_co"); };
				if (Input.GetKeyDown(KeyCode.S)) { StartCoroutine("sticklost_co");}
				break;
			case PlayerColliderCalculator.position_type.platform_left:
				if (Input.GetKeyDown(KeyCode.W)) { StopCoroutine("stickStamina_lost_co"); }
				if (Input.GetKeyDown(KeyCode.S)) { StartCoroutine("sticklost_co");}
				break;
			case PlayerColliderCalculator.position_type.platform_down:
				if (Input.GetKeyDown(KeyCode.S)) { StartCoroutine("sticklost_co"); }
				if(!PCC_left_down.on) {if(Input.GetKeyDown(KeyCode.D)) { reset_stickStamina(); }}
				else if(!PCC_right_down.on) {if(Input.GetKeyDown(KeyCode.A)) { reset_stickStamina();}}
				break;
			case PlayerColliderCalculator.position_type.platform_leftup:
				if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S)) { reset_stickStamina();}
				if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.W)) { StopCoroutine("stickStamina_lost_co"); }
				break;
			case PlayerColliderCalculator.position_type.platform_rightup:
				if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.S)) { reset_stickStamina(); }
				if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.W)) { StopCoroutine("stickStamina_lost_co"); }
				break;
			case PlayerColliderCalculator.position_type.platform_leftdown:
				if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.S)) { reset_stickStamina(); sliding = false; }
				if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.W)) { reset_stickStamina(); sliding = false; }
				break;
			case PlayerColliderCalculator.position_type.platform_rightdown:
				if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S)) { reset_stickStamina(); sliding = false; }
				if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.W)) { reset_stickStamina(); sliding = false; }
				break;
		}


		//만약 좌우 벽에 붙어있을 경우, 떨어진다면 -1f만큼 좌표 하락(초당)
		if (sliding && (PCC.get_position == PlayerColliderCalculator.position_type.platform_left
						|| PCC.get_position == PlayerColliderCalculator.position_type.platform_right)) {
			Movement(0f, -1f);
			if(PCC.get_position == PlayerColliderCalculator.position_type.platform_left) {
				if (!PCC_left_down.on) { StartCoroutine("stickStamina_lost_co"); }
			}
			else if (PCC.get_position == PlayerColliderCalculator.position_type.platform_right) {
				if (!PCC_right_down.on) { StartCoroutine("stickStamina_lost_co"); }
			}
		}

		//점프...
		if (JumpCount < 2) {
			if (Input.GetMouseButtonDown(0)) { mouseButton_down(); jump = JumpType.waek; }
			if (Input.GetMouseButtonDown(1)) { mouseButton_down(); jump = JumpType.strong; }

			if (Input.GetMouseButton(0) || Input.GetMouseButton(1)) { mouseButton_on(); }

			if ((Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)) && !jumpCancelled) { mouseButton_up(); }
		}
	}

	private void OnCollisionEnter2D(Collision2D collision) {
		rushing = false;
		if (collision.transform.CompareTag("deathBox")) {
			StartCoroutine("mo_die");
			return;
		}
		if (collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) {
			Vector2 collision_face = collision.GetContact(0).normal;
			//collision.transform.position * collision.GetContact(0).normal

			sliding = false;
			airStamina = StaminaFloat;
			playerJumpStop();
			StopCoroutine("jumping");

			if (jump == JumpType.strong) {
				if(JumpCount == 1) { rigid2D.linearVelocity = firstArrowController.get_mouse_distance_Vector * -5f;
				} else { rigid2D.linearVelocity = twiceArrowController.get_mouse_distance_Vector * -5f; }
				JumpCount = 1;
				rush_hit_platform = true;
			}
			else {
				rigid2D.constraints = RigidbodyConstraints2D.FreezeAll;

				switch (PCC.get_position) {
					case PlayerColliderCalculator.position_type.platform_right:
					case PlayerColliderCalculator.position_type.platform_left:
					case PlayerColliderCalculator.position_type.platform_down:
						reset_stickStamina();
						break;
				}

				JumpCount = 0;
			}
			//all_arrow_reset();
			jump = JumpType.nothing;
			all_arrow_reset();
		}
	}
	private void OnCollisionExit2D(Collision2D collision) {
		if (collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) {
			acting = false;
			sliding = false;
			StopCoroutine("stickStamina_lost_co");
			StopCoroutine("sticklost_co");

			JumpCount = 1;
		}
	}

	private void OnTriggerEnter2D(Collider2D collision) {
		if (collision.transform.CompareTag("respawnBox")) {
			mo_respawn_pos = new Vector3(
				collision.transform.position.x,
				collision.transform.position.y - (collision.transform.localScale.y * 0.5f) + 0.14f,
				collision.transform.position.z
				);
		}
	}

	//플레이어 좌우 움직임 구현... + 하 (상은 없음)
	private void Movement(float x, float y) {
		transform.position += new Vector3(player_move_speed * x * Time.deltaTime, player_down_speed * y * Time.deltaTime, 0f);
	}

	private void mouseButton_down() {
		if (JumpCount == 0) {
			currentArrow = firstArrow;
			currentArrowController = firstArrowController;
		}
		else {
			currentArrow = twiceArrow;
			currentArrowController = twiceArrowController;
		}

		jumpCancelled = false;

		//마우스 위치 저장
		currentArrow.SetActive(true);

		velocity_x = rigid2D.linearVelocityX;
		velocity_y = rigid2D.linearVelocityY;

		rigid2D.constraints = RigidbodyConstraints2D.FreezeAll;
		jumpCancelled = false;
		if (JumpCount > 0) {
			firstArrowController.reset_distance_and_angle();
			StopCoroutine("airStamina_lost_co");
			StartCoroutine("airStamina_lost_co");
		}

	}
	private void mouseButton_on() {
		//마우스를 꾹 누르고 있을때...
		neverCancelled = currentArrowController.get_neverCancelled;
		if (airStamina < 0f && !jumpCancelled) {
			jumpCancelled = true;
			mouseButton_up();
		}
	}
	private void mouseButton_up() {
		//마우스를 때면 발사!
		StopCoroutine("airStamina_lost_co");
		rigid2D.linearVelocity = new Vector2(velocity_x, velocity_y);
		currentArrow.SetActive(false);
		Vector3 power = currentArrowController.get_mouse_distance_Vector;
		if (power.magnitude < 0.25f || jumpCancelled || neverCancelled) {
			if (PCC.get_position == PlayerColliderCalculator.position_type.air) {
				rigid2D.constraints = RigidbodyConstraints2D.FreezeRotation;
				rigid2D.linearVelocity = new Vector2(velocity_x, velocity_y);
			}
			all_arrow_reset();
			jump = JumpType.nothing;
			return;
		}
		else {
			if (jump == JumpType.waek) { jump_type_speed = jumpType_waek_speed; }
			else { jump_type_speed = jumpType_strong_speed; }

			//rigid2D.linearVelocity = power;
			StartCoroutine("jumping", currentArrowController);
			JumpCount++;
		}
	}

	private void all_arrow_reset() {
		firstArrowController.reset_distance_and_angle();
		twiceArrowController.reset_distance_and_angle();
	}
	private void playerJumpStop() {
		playerJumpController.stop_Jump_move();
		rigid2D.constraints = RigidbodyConstraints2D.FreezeRotation;
	}
	private void reset_stickStamina() {
		StopCoroutine("sticklost_co");
		StopCoroutine("stickStamina_lost_co");
		StartCoroutine("stickStamina_lost_co");
	}

	private IEnumerator mo_die() {
		//mo 죽는 모션
		camScript.shakeCamera();
		yield return new WaitForSeconds(0.5f);
		//페이드인
		yield return new WaitForSeconds(1f);
		//리스폰
		transform.position = mo_respawn_pos;
		yield return new WaitForSeconds(0.5f);
		//페이드 아웃
	}
	private IEnumerator jumping(ArrowController arrowController) {
		WaitForSeconds wfs;
		if (jump == JumpType.waek) { wfs = new WaitForSeconds(arrowController.get_mouse_distance_Vector.magnitude * 0.1f); }
		else { wfs = new WaitForSeconds(0.3f); rushing = true;}
		//rigid2D.linearVelocity = new Vector2(0f, 1f);
		playerJumpController.set_Jump_move(arrowController, jump_type_speed);
		yield return wfs;
		playerJumpStop();
		if (jump == JumpType.waek) { rigid2D.linearVelocity = arrowController.get_mouse_distance_Vector * 4f; }
		else { 
			rigid2D.linearVelocity = arrowController.get_mouse_distance_Vector * 0.5f; 
			rushing = false;
			jumpCancelled = true;
		}
		jump = JumpType.nothing;
	}
	private IEnumerator airStamina_lost_co() {
		WaitForSeconds wfs = new WaitForSeconds(0.1f);
		while (airStamina > 0f) {
			airStamina -= 0.1f;
			yield return wfs;
		}
	}
	private IEnumerator stickStamina_lost_co() {
		//스태미나 닳는 중...
		yield return new WaitForSeconds(3f);
		//떨어질 위험 모션
		//Debug.Log("떨어지려고 함...!");
		yield return new WaitForSeconds(1f);
		//진짜 떨어진다!!
		StartCoroutine("sticklost_co");
	}
	private IEnumerator sticklost_co() {
		StopCoroutine("stickStamina_lost_co");
		switch (PCC.get_position) {
			case PlayerColliderCalculator.position_type.platform_right:
			case PlayerColliderCalculator.position_type.platform_left:
				//옆면이면 바로 떨어져잉
				sliding = true;
				break;
			case PlayerColliderCalculator.position_type.platform_down:
				//천장이면 떨어지는 모션 출력 후~
				acting = true;
				yield return new WaitForSeconds(0.65f);
				//떨어짐!
				rigid2D.linearVelocityY = -2f;
				transform.position += new Vector3(0f, -0.1f, 0f);
				rigid2D.constraints = RigidbodyConstraints2D.FreezeRotation;
				break;
			case PlayerColliderCalculator.position_type.platform_leftdown:
			case PlayerColliderCalculator.position_type.platform_rightdown:
				acting = true;
				yield return new WaitForSeconds(0.65f);
				//떨어짐!
				rigid2D.linearVelocityY = -2f;
				transform.position += new Vector3(0f, -0.14f, 0f);
				rigid2D.constraints = RigidbodyConstraints2D.FreezeRotation;
				break;
		}
	}
}
