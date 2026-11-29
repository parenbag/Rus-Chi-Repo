# IonWorks FX

Пять префабов для Unity 6.3 и Universal Render Pipeline (URP 17.3). Масштаб — 1 единица Unity на метр. Эффекты используют встроенный Particle System. Все текстуры, материалы и сетки молний входят в комплект.

| Префаб | Как использовать |
| --- | --- |
| ElectricMuzzle | Создай экземпляр на дульном срезе в момент выстрела. Направь локальную ось +Z вдоль ствола. |
| RobotImpact | Создай в точке контакта с небольшим отступом от поверхности. Локальная +Z смотрит по нормали наружу. |
| PipeSteam | Поставь на выход трубы. Локальная +Z задаёт начальное направление струи, затем пар поднимается по мировой оси Y. Работает непрерывно. |
| RobotBreak | Создай в мировых координатах в центре робота перед его удалением. Искры разлетаются во все стороны и отскакивают от 3D-коллайдеров сцены. |
| BurningLaserTrail | Сделай дочерним объектом движущегося снаряда. Огонь и угольки остаются в мировом пространстве. Длина светящейся полосы зависит от скорости снаряда. |

## Выстрел и попадание

Вызов создания ElectricMuzzle можно поместить в существующее событие анимации EnemyShoot(). Следующий фрагмент предполагает, что muzzle — точка выстрела, hit — результат RaycastHit, а остальные ссылки назначены на соответствующие префабы.

~~~csharp
Instantiate(electricMuzzle, muzzle.position, muzzle.rotation);
Instantiate(robotImpact, hit.point + hit.normal * 0.012f, Quaternion.LookRotation(hit.normal));
~~~

ElectricMuzzle, RobotImpact и RobotBreak запускаются при создании и удаляют свой экземпляр после завершения. Для RobotBreak используй Instantiate(robotBreak, transform.position, Quaternion.identity) без родителя, чтобы удаление робота не оборвало эффект.

## Завершение огненного следа

Перед удалением снаряда отсоедини экземпляр следа, чтобы ранее испущенные частицы успели погаснуть. Здесь trailFx — корневой GameObject экземпляра BurningLaserTrail.

~~~csharp
trailFx.transform.SetParent(null, true);
trailFx.GetComponent<TrailRenderer>().emitting = false;
trailFx.GetComponent<ParticleSystem>().Stop(true, ParticleSystemStopBehavior.StopEmitting);
Destroy(trailFx, 1f);
~~~

## Перенос в другой проект

В другом проекте с URP выбери Assets → Import Package → Custom Package и открой IonWorksFX.unitypackage. В Project префабы находятся в Assets/IonWorksFX/Prefabs. Для ручного переноса копируй папку IonWorksFX целиком вместе с файлами .meta.
