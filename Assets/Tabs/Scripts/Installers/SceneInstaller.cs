using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [SerializeField] private NavigationMenu navigationMenu;

    public override void InstallBindings()
    {
        // Регистрируем только один класс навигации вместо двух
        Container.Bind<NavigationController>().AsSingle();
        Container.BindInstance(navigationMenu).AsSingle();
    }
}
