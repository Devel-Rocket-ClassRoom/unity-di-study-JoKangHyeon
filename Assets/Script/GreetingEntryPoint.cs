using UnityEngine;
using VContainer.Unity;

public class GreetingEntryPoint : IStartable, ITickable
{
    private readonly GreetingService m_greeting;

    public GreetingEntryPoint(GreetingService service)
    {
        this.m_greeting = service;
    }

    public void Start()
    {
        m_greeting.Greet();
    }

    public void Tick()
    {
        if (Time.frameCount % 60 == 0)
        {
            Debug.Log($"Tick {Time.frameCount}");
        }
    }
}
