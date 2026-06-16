using System;
using System.Collections.Generic;

[Serializable]
public class MoleGameConfigure
{
    public float moleMoveTime = 1f;
    public float moleWaitTime = 0.5f;

    public float moleMoveDisatnce = 1.5f;
    public float moleSpawnTime = 2f;

    public float gameTime = 15f;

    public List<Mole> moles;
}