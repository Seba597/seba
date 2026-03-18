using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class characktermovement : MonoBehaviour
{
    private const string V = "miniGun";
    [SerializeField] float shiftSpeed = 10f;
    [SerializeField] float jumpForce = 7f;
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] Animator anim;
    [SerializeField] GameObject pistol, rifle, miniGun;
    [SerializeField] Image pistolUI, rifleUI, miniGunUI, cusror;
    float stamina = 5f;
    float currentSpeed;
    bool isGrounded = true;
    bool isPistol, isRifle, isMiniGun;
    Rigidbody rb;
    Vector3 direction;
    private int health;
    public enum Weapons
    {
        None,
        Pistol,
        Rifle,
        MiniGun
    }
    //Weapons weapons = Weapons.None;



    // Referencja do AudioSource
    [SerializeField] AudioSource characterSounds;
    // Referencja do klipu audio skoku
    [SerializeField] AudioClip jump;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = movementSpeed;
        anim = GetComponent<Animator>();
        health = 100;
    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        direction = new Vector3(moveHorizontal, 0.0f, moveVertical);
        direction = transform.TransformDirection(direction);

        if (direction.x != 0 || direction.z != 0)
        {
            anim.SetBool("Run", true);
            // Je¿eli AudioSource nie odtwarza ¿adnych dŸwiêków i jesteœmy na ziemi, to...
            if (!characterSounds.isPlaying && isGrounded)
            {
                // Odtwarzanie dŸwiêku
                characterSounds.Play();
            }
        }

        if (direction.x == 0 && direction.z == 0)
        {
            anim.SetBool("Run", false);
            // Wy³¹czanie dŸwiêku, gdy postaæ siê zatrzymuje
            characterSounds.Stop();
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(new Vector3(0f, jumpForce, 0f), ForceMode.Impulse);
            isGrounded = false;
            anim.SetBool("Jump", true);
            // Wy³¹czanie dŸwiêku biegu
            characterSounds.Stop();
            // Tworzenie tymczasowego Ÿród³a audio dla skoku
            AudioSource.PlayClipAtPoint(jump, transform.position);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            currentSpeed = shiftSpeed;
        }
        else
        {
            currentSpeed = movementSpeed;
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (stamina > 0)
            {
                stamina -= Time.deltaTime;
                currentSpeed = shiftSpeed;
            }
            else
            {
                currentSpeed = movementSpeed;
            }
        }
        else if (!Input.GetKey(KeyCode.LeftShift))
        {
            stamina += Time.deltaTime;
            currentSpeed = movementSpeed;
        }
        if (stamina > 5f)
        {
            stamina = 5f;
        }
        else if (stamina < 0)
        {
            stamina = 0;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) && isPistol)
        {
            ChooseWeapon(Weapons.Pistol);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && isRifle)
        {
            ChooseWeapon(Weapons.Rifle);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3) && isMiniGun)
        {
            ChooseWeapon(Weapons.MiniGun);
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(transform.position + direction * currentSpeed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
        anim.SetBool("Jump", false);
    }


    public void ChooseWeapon(Weapons weapons)
    {
        anim.SetBool("Pistol", weapons == Weapons.Pistol);
        anim.SetBool("Assault", weapons == Weapons.Rifle);
        anim.SetBool("MiniGun", weapons == Weapons.MiniGun);
        anim.SetBool("NoWeapon", weapons == Weapons.None);
        pistol.SetActive(weapons == Weapons.Pistol);
        rifle.SetActive(weapons == Weapons.Rifle);
        miniGun.SetActive(weapons == Weapons.MiniGun);

        if (weapons != Weapons.None)
        {
            cusror.enabled = true;
        }
        else
        {
            cusror.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
        {
            case "Pistol":
                if (!isPistol)
                {
                    isPistol = true;
                    pistolUI.color = Color.white;
                    ChooseWeapon(Weapons.Pistol);
                }
                break;
            case "Rifle":
                if (!isRifle)
                {
                    isRifle = true;
                    rifleUI.color = Color.white;
                    ChooseWeapon(Weapons.Rifle);
                }
                break;
            case "MiniGun":
                if (!isMiniGun)
                {
                    isMiniGun = true;
                    miniGunUI.color = Color.white;
                    ChooseWeapon(Weapons.MiniGun);
                }
                break;
            default:
                break;
        }
        Destroy(other.gameObject);
    }

    public void ChangeHealth(int count)
    {
        // odejmowanie zdrowia
        health -= count;
        // jeœli zdrowie spadnie do zera lub ni¿ej, to...
        if (health <= 0)
        {
            // Aktywowanie animacji œmierci
            anim.SetBool("Die", true);
            // Usuniêcie broni
            ChooseWeapon(Weapons.None);
            // Wy³¹czenie skryptu PlayerController, co uniemo¿liwia ruch gracza
            this.enabled = false;
            //Przetestujemy to wkrótce, jak tylko zaimplementujemy przeciwników!



            //coœ siê stanie
        }



    }
}