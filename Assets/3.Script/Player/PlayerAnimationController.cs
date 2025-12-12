using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour {
	#region 선언 변수들
	private bool isTwiceJump = false;
	private bool dropping = false;
	private Quaternion save_rotation;
	private ContactPoint2D current_collision;
	private PlayerColliderCalculator.position_type pre_position = PlayerColliderCalculator.position_type.platform_up;
	private PlayerColliderCalculator.position_type cur_position;

	private Animator animator;
	private Animator rolling_animator;
	private SpriteRenderer render;
	private Rigidbody2D rigid2D;

	private PlayerController playerController;
	private PlayerColliderCalculator PCC;

	//외부 컴포넌트
	[SerializeField] private GameObject firstArrow;
	[SerializeField] private GameObject secondArrow;
	private ArrowController firstArrowController;
	private ArrowController twiceArrowController;

	//애니메이션, 이펙트 외부 컴포넌트 
	//(프리팹으로 생성된 오브젝트들은, 플레이어를 따라가는 것이 아닌, 독립적으로 생성된 위치에 고정되어있어야 하기 때문.)
	[SerializeField] private GameObject mo_eye;
	[SerializeField] private GameObject mo_eye_shake;
	[SerializeField] private GameObject landing_effect_Prefabs;
	[SerializeField] private GameObject jump_effect_slime_Prefabs;
	[SerializeField] private GameObject jump_effect_wind_Prefabs;
	[SerializeField] private GameObject twiceJump_effect_Prefabs;
	[SerializeField] private GameObject twiceJump_Rolling_effect;
	[SerializeField] private GameObject rush_effect;
	[SerializeField] private GameObject rush_hit_platform_effect_Prefabs;
	[SerializeField] private GameObject fadeUI;

	private EyeController mo_eye_controller;
	//private EyeController mo_eye_shake_controller;
	private SpriteRenderer eye_render;
	private SpriteRenderer eye_shake_render;
	private GameObject landing_effect;
	private GameObject jump_effect_slime;
	private GameObject jump_effect_wind;
	private GameObject twiceJump_effect;
	private GameObject rush_hit_platform_effect;
	private FadeController fadeUIcontroller;
	private DeadParticleSystem DPS;
	#endregion

	private void Awake() {
		transform.TryGetComponent(out animator);
		transform.TryGetComponent(out render);
		transform.TryGetComponent(out rigid2D);
		transform.TryGetComponent(out playerController);
		transform.TryGetComponent(out PCC);

		GameObject.FindGameObjectWithTag("RollingEffect").TryGetComponent(out rolling_animator);
		twiceJump_Rolling_effect.SetActive(false);

		firstArrow.TryGetComponent(out firstArrowController);
		secondArrow.TryGetComponent(out twiceArrowController);

		mo_eye.TryGetComponent(out mo_eye_controller);
		mo_eye.TryGetComponent(out eye_render);
		//mo_eye_shake.TryGetComponent(out mo_eye_shake_controller);
		mo_eye_shake.TryGetComponent(out eye_shake_render);


		landing_effect = Instantiate(landing_effect_Prefabs);
		landing_effect.SetActive(false);

		jump_effect_slime = Instantiate(jump_effect_slime_Prefabs);
		jump_effect_slime.SetActive(false);

		jump_effect_wind = Instantiate(jump_effect_wind_Prefabs);
		jump_effect_wind.SetActive(false);

		twiceJump_effect = Instantiate(twiceJump_effect_Prefabs);
		twiceJump_effect.SetActive(false);

		rush_effect.SetActive(false);

		rush_hit_platform_effect = Instantiate(rush_hit_platform_effect_Prefabs);
		rush_hit_platform_effect.SetActive(false);

		fadeUI.TryGetComponent(out fadeUIcontroller);
		transform.TryGetComponent(out DPS);
	}

	private void Update() {
		//플레이어 포지션 변환 감지
		cur_position = PCC.get_position;
		if (cur_position != pre_position) {
			animator.SetBool("isMove", false);
			animator.SetBool("isMoSlide", false);
			save_rotation = transform.rotation;
			playerRotation();
		}
		pre_position = cur_position;

		if (PCC.get_isActing) { return; }

		if (Input.GetKey(KeyCode.A) && PCC.get_position == PlayerColliderCalculator.position_type.platform_up) { flip_sprite(true); }
		else if (Input.GetKey(KeyCode.D) && PCC.get_position == PlayerColliderCalculator.position_type.platform_up) {flip_sprite(false);} 
		else {
			if ((rigid2D.linearVelocityX < 0f 
					|| firstArrowController.get_mouse_arrow_angle < 0 || twiceArrowController.get_mouse_arrow_angle < 0 )
				&& (PCC.get_position == PlayerColliderCalculator.position_type.platform_up
					|| PCC.get_position == PlayerColliderCalculator.position_type.air)) {
				//왼쪽 바라보기
				flip_sprite(true);
			}
			else if ((rigid2D.linearVelocityX > 0f 
						|| firstArrowController.get_mouse_arrow_angle > 0 || twiceArrowController.get_mouse_arrow_angle > 0 )
					&& (PCC.get_position == PlayerColliderCalculator.position_type.platform_up 
						|| PCC.get_position == PlayerColliderCalculator.position_type.air)) {
				//오른쪽 바라보기
				flip_sprite(false);
			}
		}

		//플레이어 스프라이트 좌우 계산

		//플레이어 좌우 무빙 스프라이트 애니메이션

		if (PCC.get_position == PlayerColliderCalculator.position_type.platform_up) {
			if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)) { update_ismove(true); };
			if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D)) { update_ismove(false); }
			if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D)) { keyup_event(); }
		}

		//플레이어 ㅇ밑으로 움직이게 하는거
		if (PCC.get_position == PlayerColliderCalculator.position_type.platform_left
			|| PCC.get_position == PlayerColliderCalculator.position_type.platform_right
			|| PCC.get_position == PlayerColliderCalculator.position_type.platform_down) {
			if (Input.GetKey(KeyCode.S)) {
				StopCoroutine("stickStamina_lost_co");
				sticklost_co();
			}
		}

		//플레이어 도약 준비 및 발사
		if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) { mouseButton_down(); }
		if (Input.GetMouseButton(0) || Input.GetMouseButton(1)) { mouseButton_on(); }
		if ((Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)) && !playerController.get_JumpCancelled) { mouseButton_up(); }

		//플레이어 상승 하강 방향에 따른 스프라이트 변경
		if (animator.GetInteger("isJumpState") > 1 || rigid2D.linearVelocityY != 0f) {
			if (rigid2D.linearVelocityY >= 0.0f) { animator.SetInteger("isJumpState", 2); }
			else if (rigid2D.linearVelocityY < 0f) { animator.SetInteger("isJumpState", 3); }
		}
	}

	private void OnCollisionEnter2D(Collision2D collision) {
		isTwiceJump = false;
		player_dropping_co_stop();
		StopCoroutine("rush_effect_co");
		StopCoroutine("rush_effect_end_co");
		rush_effect.SetActive(false);
		if (collision.transform.CompareTag("deathBox")) {
			StartCoroutine("mo_die");
			return;
		}
		if (collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) {
			animator.SetInteger("isJumpState", 0);
			if (playerController.rush_hit_platform) {
				StopCoroutine("rush_effect_end_co");
				StartCoroutine("rush_hit_platform_effect_co");
				playerController.rush_hit_platform = false;
			}
			else {
				StartCoroutine("landing_effect_co");
			}

		}

		//플레이어 벽 위치에 따른 다른 스프라이트 발동
		playerRotation();
		if (PCC.get_position != PlayerColliderCalculator.position_type.platform_up) {
			mo_eye_controller.vector_set(((Vector3)collision.GetContact(0).normal * -0.04f));
			current_collision = collision.GetContact(0);
			StartCoroutine("mo_stick_wall_open_eye");
			if (PCC.get_position != PlayerColliderCalculator.position_type.platform_leftup
			   || PCC.get_position != PlayerColliderCalculator.position_type.platform_rightup) {
				StartCoroutine("stickStamina_lost_co");
			}
		}

		animator.SetFloat("TwiceJump_Speed", 1f);
		rolling_animator.SetFloat("TwiceJump_Speed", 1f);
	}
	private void OnCollisionExit2D(Collision2D collision) {
		isTwiceJump = true;
		mo_eye.SetActive(false);
		player_rotation(Quaternion.identity, false);
		dropping = false;
		StopCoroutine("mo_stick_wall_open_eye");
		player_dropping_co_stop();
		if ((collision.transform.CompareTag("Platform") || collision.transform.CompareTag("Box")) 
			&& !dropping 
			&& playerController.get_jump_type == PlayerController.JumpType.waek) {
			StopCoroutine("jump_effect_slime_co");
			StopCoroutine("jump_effect_wind_co");
			if (playerController.get_JumpCount == 1) {
				StartCoroutine("jump_effect_slime_co");
				StartCoroutine("jump_effect_wind_co");
			}
		}

	}

	private IEnumerator landing_effect_co() {
		landing_effect.transform.rotation = transform.rotation;
		landing_effect.transform.position = transform.position;
		landing_effect.SetActive(true);
		yield return new WaitForSeconds(0.45f);
		landing_effect.SetActive(false);
	}
	private IEnumerator jump_effect_slime_co() {
		jump_effect_slime.transform.position = transform.position;
		jump_effect_slime.transform.rotation = Quaternion.AngleAxis(firstArrowController.get_mouse_arrow_angle, Vector3.back);
		jump_effect_slime.SetActive(true);
		yield return new WaitForSeconds(0.4f);
		jump_effect_slime.SetActive(false);
	}
	private IEnumerator jump_effect_wind_co() {
		jump_effect_wind.transform.rotation = save_rotation;
		jump_effect_wind.transform.position = transform.position + new Vector3(-rigid2D.linearVelocityX, -rigid2D.linearVelocityY, 0f) * 0.05f; //땅에서 자연스럽게 출력
		jump_effect_wind.SetActive(true);
		yield return new WaitForSeconds(0.3f);
		jump_effect_wind.SetActive(false);
	}
	private IEnumerator airStamina_lost_co() {
		float spin_speed = 1f;
		WaitForSeconds wfs = new WaitForSeconds(0.1f);

		while (playerController.get_airStamina > 0f) {
			if (playerController.get_airStamina < 1.2f) {
				spin_speed -= 0.1f;
				if (spin_speed < 0.2f) { spin_speed = 0.2f; }
				animator.SetFloat("TwiceJump_Speed", spin_speed);
				rolling_animator.SetFloat("TwiceJump_Speed", spin_speed);
			}
			yield return wfs;
		}
	}
	private IEnumerator twiceJump_effect_co() {
		twiceJump_effect.transform.rotation = Quaternion.AngleAxis(90f - twiceArrowController.get_mouse_arrow_angle, Vector3.forward);
		twiceJump_effect.transform.position = transform.position + new Vector3(0f, -0.1f, 0f); //땅에서 자연스럽게 출력
		twiceJump_effect.SetActive(true);
		yield return new WaitForSeconds(0.4f);
		twiceJump_effect.SetActive(false);
	}
	private IEnumerator mo_jump_ready_open_eye() {
		yield return new WaitForSeconds(0.2f);
		mo_eye_shake.SetActive(true);
	}
	private IEnumerator mo_stick_wall_open_eye() {
		yield return new WaitForSeconds(0.6f);
		mo_eye.SetActive(true);
		mo_eye.transform.position = transform.position + (Vector3)(current_collision.normal * -0.04f);
	}
	private IEnumerator stickStamina_lost_co() {
		//스태미나 닳는 중...
		yield return new WaitForSeconds(3f);
		//떨어질 위험 모션
		mo_eye.SetActive(false);
		if (animator.GetInteger("corner_behavior") != 7) {
			animator.SetBool("isMoDropWarning", true);
		}
		yield return new WaitForSeconds(1f);
		//진짜 떨어진다!!
		sticklost_co();
	}
	private IEnumerator rush_effect_co(ArrowController arrowController) {
		rush_effect.transform.rotation = Quaternion.AngleAxis(arrowController.get_mouse_arrow_angle, Vector3.back);
		rush_effect.SetActive(true);
		yield return new WaitForSeconds(0.3f);
		rush_effect.SetActive(false);
	}
	private IEnumerator rush_effect_end_co() {
		yield return new WaitForSeconds(0.3f);
		StartCoroutine("rush_hit_platform_effect_co");
	}
	private IEnumerator rush_hit_platform_effect_co() {
		rush_hit_platform_effect.transform.position = transform.position;
		rush_hit_platform_effect.SetActive(true);
		yield return new WaitForSeconds(0.5f);
		rush_hit_platform_effect.SetActive(false);
	}

	private IEnumerator mo_die() {
		Color color = render.color;
		//mo 죽는 파티클
		DPS.deadParticle();
		color.a = 0f;
		render.color = color;
		yield return new WaitForSeconds(0.5f);
		//페이드인
		fadeUIcontroller.fadeInUI();
		yield return new WaitForSeconds(1f);
		//리스폰
		color.a = 1f;
		render.color = color;
		yield return new WaitForSeconds(0.5f);
		//페이드 아웃
		fadeUIcontroller.fadeOutUI();
	}

	private void update_ismove(bool isMove) {
		animator.SetBool("isMove", isMove);
		mo_eye_shake.SetActive(false);
	}

	private void keyup_event() {
		StopCoroutine("mo_jump_ready_open_eye");
		if (!animator.GetBool("isMove") && animator.GetInteger("isJumpState") == 1) {
			StartCoroutine("mo_jump_ready_open_eye");
		}
	}

	private void mouseButton_down() {
		animator.SetInteger("isJumpState", 1);
		if (isTwiceJump && !playerController.get_isRushing) {
			animator.SetBool("isTwiceJump", isTwiceJump);
			twiceJump_Rolling_effect.transform.position = transform.position;
			twiceJump_Rolling_effect.SetActive(true);
		}
		else if (PCC.get_position == PlayerColliderCalculator.position_type.platform_up) {
			StartCoroutine("mo_jump_ready_open_eye");

		}

		if (playerController.get_JumpCount > 0) {
			StopCoroutine("airStamina_lost_co");
			StartCoroutine("airStamina_lost_co");
		}
	}
	private void mouseButton_on() {
		if (playerController.get_airStamina < 0f && playerController.get_JumpCancelled) {
			twiceJump_Rolling_effect.SetActive(false);
			mouseButton_up();
		}
		//arrowController.get_mouse_distance_Vector
	}
	private void mouseButton_up() {
		StopCoroutine("airStamina_lost_co");
		StopCoroutine("mo_jump_ready_open_eye");
		StopCoroutine("mo_stick_wall_open_eye");
		mo_eye_shake.SetActive(false);
		if (firstArrowController.get_mouse_distance_Vector.magnitude < 0.25f || twiceArrowController.get_mouse_distance_Vector.magnitude < 0.25f) {
			animator.SetInteger("isJumpState", 0);
		}
		else {
			animator.SetInteger("isJumpState", 2);
		}
		if (isTwiceJump && !playerController.get_JumpCancelled) { StartCoroutine("twiceJump_effect_co"); }
		if (playerController.get_jump_type == PlayerController.JumpType.strong) {
			transform.rotation = Quaternion.identity;
			StartCoroutine("rush_effect_co", playerController.get_currnetArrowController);
			StartCoroutine("rush_effect_end_co");
		}

		isTwiceJump = false;
		animator.SetBool("isTwiceJump", isTwiceJump);
		twiceJump_Rolling_effect.SetActive(false);
	}

	private void flip_sprite(bool value) {
		render.flipX = value;
		eye_render.flipX = value;
		eye_shake_render.flipX = value;
	}
	private void player_rotation(Quaternion rotation, bool isStickWall) {
		transform.rotation = rotation;
		animator.SetBool("isStickWall", isStickWall);
	}
	private void player_dropping_co_stop() {
		StopCoroutine("stickStamina_lost_co");
		animator.SetBool("isMoDropWarning", false);
		animator.SetBool("isMoDrop", false);
		animator.SetBool("isMoSlide", false);
		mo_eye.SetActive(false);
	}
	private void sticklost_co() {
		switch (PCC.get_position) {
			case PlayerColliderCalculator.position_type.platform_right:
			case PlayerColliderCalculator.position_type.platform_left:
				//옆면이면 바로 떨어져잉
				mo_eye.SetActive(true);
				animator.SetBool("isMoSlide", true);
				//mo_eye.transform.position = transform.position + ((Vector3)current_collision.normal * -0.07f + new Vector3(0f, -0.03f, 0f));
				mo_eye_controller.vector_set(current_collision.normal * -0.07f + new Vector2(0f, -0.03f));
				break;
			case PlayerColliderCalculator.position_type.platform_down:
			case PlayerColliderCalculator.position_type.platform_leftdown:
			case PlayerColliderCalculator.position_type.platform_rightdown:
				//천장이면 떨어지는 모션 출력 후~
				dropping = true;
				animator.SetBool("isMoDrop", true);
				animator.SetInteger("corner_behavior", 8);
				mo_eye.SetActive(false);
				break;

		}
	}
	private void reset_stickStamina() {
		animator.SetBool("isMoDropWarning", false);
		StopCoroutine("stickStamina_lost_co");
		StartCoroutine("stickStamina_lost_co");
	}

	//0 = mo_conrner_to_idle -> idle / mo_corner_to_wall -> mo_stick_wall
	//1 = mo_wall_to_corner
	//2 = mo_corner_idle
	//3 = mo_corner_to_idle (motion)
	//4 = mo_corner_to_wall
	//5 = mo_corner_to_top

	//6 = 예외. mo가 코너 하단으로 가는 모션
	//7 = 예외. mo가 코너 하단에 존재.
	//8 = mo_corner_drop

	//-1 , -6 = reverse
	private void corner_behavior(int value) {
		animator.SetInteger("corner_behavior", value);
	}
	private IEnumerator corner_animation_delay(int value) {
		mo_eye.SetActive(false);
		corner_behavior(value);
		yield return new WaitForSeconds(0.25f);
		switch (value) {
			case -1:
			case 1:
				corner_behavior(2);
				break;
			case 3:
				corner_behavior(0);
				break;
			case 4:
			case 5:
				animator.SetBool("isStickWall", true);
				corner_behavior(0);
				yield return new WaitForSeconds(0.6f);
				mo_eye.SetActive(true);
				StartCoroutine("stickStamina_lost_co");
				break;
			case -6:
			case 6:
				corner_behavior(7);
				StartCoroutine("stickStamina_lost_co");
				yield return new WaitForSeconds(0.6f);
				mo_eye.SetActive(true);
				break;
		}
		if (PCC.get_position == PlayerColliderCalculator.position_type.platform_up) { mo_eye.SetActive(false); }
		else { mo_eye.SetActive(true); }
	}
	public void playerRotation() {
		switch (PCC.get_position) {
			case PlayerColliderCalculator.position_type.air:
				corner_behavior(0);
				//mo_eye_controller.vector_set(Vector2.zero);
				break;

			#region platform_up
			case PlayerColliderCalculator.position_type.platform_up:
				player_rotation(Quaternion.identity, false);
				if (pre_position == PlayerColliderCalculator.position_type.platform_leftup
					|| pre_position == PlayerColliderCalculator.position_type.platform_rightup) {
					StartCoroutine("corner_animation_delay", 3);
				}
				mo_eye.transform.rotation = transform.rotation;
				break;
			#endregion
			#region platform_right
			case PlayerColliderCalculator.position_type.platform_right:
				animator.SetBool("isStickWall", true);
				reset_stickStamina();
				player_rotation(Quaternion.AngleAxis(-90f, Vector3.forward), true);
				if (pre_position == PlayerColliderCalculator.position_type.platform_rightup) {
					flip_sprite(true);
					StartCoroutine("corner_animation_delay", 4);
				}
				else if (pre_position == PlayerColliderCalculator.position_type.platform_rightdown) {
					flip_sprite(false);
					StartCoroutine("corner_animation_delay", 4);
				}
				mo_eye.transform.rotation = transform.rotation;
				break;
			#endregion
			#region platform_down
			case PlayerColliderCalculator.position_type.platform_down:
				animator.SetBool("isStickWall", true);
				player_rotation(Quaternion.AngleAxis(180f, Vector3.forward), true);
				if (pre_position == PlayerColliderCalculator.position_type.platform_rightdown
					|| pre_position == PlayerColliderCalculator.position_type.platform_leftdown) {
					StartCoroutine("corner_animation_delay", 5);
				}
				mo_eye.transform.rotation = transform.rotation;
				break;
			#endregion
			#region platform_left
			case PlayerColliderCalculator.position_type.platform_left:
				reset_stickStamina();
				player_rotation(Quaternion.AngleAxis(90f, Vector3.forward), true);
				if (pre_position == PlayerColliderCalculator.position_type.platform_leftup) {
					flip_sprite(false);
					StartCoroutine("corner_animation_delay", 4);
				}
				else if (pre_position == PlayerColliderCalculator.position_type.platform_leftdown) {
					flip_sprite(true);
					StartCoroutine("corner_animation_delay", 4);
				}
				mo_eye.transform.rotation = transform.rotation;
				break;
			#endregion
			#region platform_leftup
			case PlayerColliderCalculator.position_type.platform_leftup:
				flip_sprite(false);
				StopCoroutine("stickStamina_lost_co");
				player_rotation(Quaternion.identity, false);
				if (pre_position == PlayerColliderCalculator.position_type.platform_up) {
					StartCoroutine("corner_animation_delay", 1);
				}
				else if (pre_position == PlayerColliderCalculator.position_type.platform_left) {
					StartCoroutine("corner_animation_delay", -1);
				}
				mo_eye_controller.vector_set(new Vector2(0.03f, -0.03f));
				mo_eye.transform.rotation = Quaternion.identity;
				mo_eye.transform.rotation = Quaternion.AngleAxis(45f, Vector3.forward);
				break;
			#endregion
			#region platform_rightup
			case PlayerColliderCalculator.position_type.platform_rightup:
				flip_sprite(true);
				StopCoroutine("stickStamina_lost_co");
				player_rotation(Quaternion.identity, false);
				if (pre_position == PlayerColliderCalculator.position_type.platform_up) {
					StartCoroutine("corner_animation_delay", 1);
				}
				else if (pre_position == PlayerColliderCalculator.position_type.platform_right) {
					StartCoroutine("corner_animation_delay", -1);
				}
				mo_eye.transform.rotation = Quaternion.identity;
				mo_eye.transform.rotation = Quaternion.AngleAxis(-45f, Vector3.forward);
				break;
			#endregion
			#region platform_leftdown
			case PlayerColliderCalculator.position_type.platform_leftdown:
				flip_sprite(true);
				reset_stickStamina();
				player_rotation(Quaternion.AngleAxis(180f, Vector3.forward), true);
				StartCoroutine("stickStamina_lost_co");
				if (pre_position == PlayerColliderCalculator.position_type.platform_left) {
					StartCoroutine("corner_animation_delay", -6); 
				}
				else if (pre_position == PlayerColliderCalculator.position_type.platform_down) {
					StartCoroutine("corner_animation_delay", 6);
				}
				mo_eye_controller.vector_set(new Vector2(0.03f, 0.03f));
				mo_eye.transform.rotation = Quaternion.identity;
				mo_eye.transform.rotation = Quaternion.AngleAxis(135f, Vector3.forward);
				break;
			#endregion
			#region platform_rightdown
			case PlayerColliderCalculator.position_type.platform_rightdown:
				flip_sprite(false);
				reset_stickStamina();
				player_rotation(Quaternion.AngleAxis(-180f, Vector3.forward), true);
				StartCoroutine("stickStamina_lost_co");
				if (pre_position == PlayerColliderCalculator.position_type.platform_right) {
					StartCoroutine("corner_animation_delay", -6);
				}
				else if (pre_position == PlayerColliderCalculator.position_type.platform_down) {
					StartCoroutine("corner_animation_delay", 6);
				}
				mo_eye_controller.vector_set(new Vector2(-0.03f, 0.03f));
				mo_eye.transform.rotation = Quaternion.identity;
				mo_eye.transform.rotation = Quaternion.AngleAxis(-135f, Vector3.forward);
				break;
				#endregion
		}
	}
}
