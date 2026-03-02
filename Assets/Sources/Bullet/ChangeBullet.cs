using System;
using System.Collections;
using UnityEngine;

public class ChangeBullet
{
    public BulletType CurrentBullet { get; private set; }
    public event Action<BulletType> OnBulletChanged;

    public ChangeBullet()
    {
        CurrentBullet = BulletType.NATO;
    }

    public void ToggleBullet()
    {
        CurrentBullet = CurrentBullet == BulletType.NATO ? BulletType.Winchester : BulletType.NATO;
        OnBulletChanged?.Invoke(CurrentBullet);
    }
}
