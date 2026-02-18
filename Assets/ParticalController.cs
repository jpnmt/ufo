using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticalController : MonoBehaviour
{
    private ParticleSystem ps;
    // Start is called before the first frame update
    void Start()
    {
        ps = GetComponent<ParticleSystem>();
    }

    public void PolayParticle()
    {
        ps.Play();
    }

    public void PauseParticle()
    {
        ps.Pause();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
