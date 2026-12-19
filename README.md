# Лабораторная работа №5. Машина состояний (паттерн State)

## О проекте

Демонстрация паттерна State (Finite State Machine) в Godot 4.7 (C#).
Сущность — охранник (Guard) — управляется конечным автоматом из 5 состояний,
каждое из которых инкапсулировано в отдельный класс-наследник State и имеет
собственную логику, визуальную обратную связь и условия перехода.

Тема выбрана с заделом на экзаменационный проект «Система стелса и уровней тревоги»:
AlertComponent хранит числовой уровень тревоги, VisionComponent — детекцию по радиусу.
На экзамене они расширяются (LOS, шум, затухание, несколько охранников) без переписывания FSM.

## Где находится машина состояний

Ядро FSM — три элемента:

1. State (Scripts/States/State.cs) — абстрактный класс с методами Enter / Process / Exit.
2. StateMachine (Scripts/Components/StateMachine.cs) — контекст: хранит CurrentState,
   делегирует ему Enter / Process / Exit, принимает вызовы ChangeState от состояний.
   Сам не решает, когда переходить.
3. 5 конкретных состояний (Scripts/States/*.cs) — каждое проверяет условие перехода
   в Process и вызывает StateMachine.ChangeState(...).

Guard (Scripts/Guard/Guard.cs) — точка сборки: в _Ready() находит компоненты,
подписывается на сигналы и запускает стартовое состояние (PatrolState).

## Диаграмма состояний

```mermaid
stateDiagram-v2
	[*] --> Patrol

	Patrol --> Suspicious: IsTargetInDetectionRange()
	Suspicious --> Patrol: !IsTargetInDetectionRange()
	Suspicious --> Chase: elapsed >= SuspicionTime

	Chase --> Search: !IsTargetWithinLoseRange() for LoseTargetTime
	Search --> Chase: IsTargetInDetectionRange()
	Search --> Return: elapsed >= SearchDuration

	Return --> Patrol: arrived at patrol point
	Return --> Suspicious: IsTargetInDetectionRange()

	note right of Patrol
		Уровень тревоги: Patrol
		Цвет: зелёный
		Действие: обход маршрута
	end note

	note right of Suspicious
		Уровень тревоги: Suspicious
		Цвет: жёлтый
		Действие: стоит, ждёт SuspicionTime
	end note

	note right of Chase
		Уровень тревоги: Chase
		Цвет: красный
		Действие: бежит к LastKnownTargetPosition
	end note

	note right of Search
		Уровень тревоги: Chase
		Цвет: оранжевый
		Действие: идёт к LastKnownTargetPosition, ждёт SearchDuration
	end note

	note right of Return
		Уровень тревоги: Patrol
		Цвет: серый
		Действие: идёт к ближайшей точке патруля
	end note
```

Тупиковых состояний нет: у каждого есть выход по времени, расстоянию или событию.

## UML-диаграмма классов

```mermaid
classDiagram
	class State {
		<<abstract>>
		#Guard Guard
		#StateMachine StateMachine
		+Enter()
		+Process(delta)
		+Exit()
	}

	State <|-- PatrolState
	State <|-- SuspiciousState
	State <|-- ChaseState
	State <|-- SearchState
	State <|-- ReturnState

	class StateMachine {
		+State CurrentState
		+ChangeState(State newState)
		+OnStateChanged(string stateName)
	}

	class Guard {
		+float SuspicionTime
		+float LoseTargetTime
		+float SearchDuration
		+float CatchDelay
		+VisionComponent Vision
		+MovementComponent Movement
		+AlertComponent Alert
		+StateMachine StateMachine
		+SetMeshColor(Color color)
	}

	class VisionComponent {
		+float DetectionRadius
		+float LoseTargetRadius
		+Node3D Target
		+Vector3 LastKnownTargetPosition
		+IsTargetInDetectionRange() bool
		+IsTargetWithinLoseRange() bool
		+GetDistanceToTarget() float
	}

	class MovementComponent {
		+float PatrolSpeed
		+float ChaseSpeed
		+float SearchSpeed
		+float ReturnSpeed
		+float Gravity
		+float ArrivalThreshold
		+Array~Node3D~ PatrolPoints
		+MoveTo(Vector3, float, double) bool
		+MoveAlongPatrol(float, double) bool
		+SetNearestPatrolIndex()
	}

	class AlertComponent {
		+int PatrolLevel
		+int SuspiciousLevel
		+int ChaseLevel
		+int CurrentLevel
		+SetLevel(int newLevel)
		+OnLevelChanged(int newLevel)
	}

	class Player {
		+float MoveSpeed
		+float Gravity
	}

	StateMachine --> State : holds
	State --> Guard : uses
	State --> StateMachine : changes
	Guard --> StateMachine : owns
	Guard --> VisionComponent : owns
	Guard --> MovementComponent : owns
	Guard --> AlertComponent : owns
	VisionComponent --> Player : tracks
```

## Сцены

Scenes/TestLevel.tscn — тестовый уровень. Корневая сцена Node3D с освещением, камерой, полом и инстансами сущностей. Содержит инстансы Guard.tscn и Player.tscn, а также три маркерные точки маршрута патруля (PatrolPoint1, PatrolPoint2, PatrolPoint3).

Scenes/Guard.tscn — охранник. Сущность CharacterBody3D со всеми компонентами: VisionComponent, MovementComponent, AlertComponent, StateMachine, CatchArea (Area3D с SphereShape3D радиусом 1.2), MeshInstance3D (CapsuleMesh), CollisionShape3D (CapsuleShape3D) и Label3D для отображения имени текущего состояния. Инстансируется на уровень.

Scenes/Player.tscn — игрок. Тестовая сущность CharacterBody3D с CapsuleMesh и CapsuleShape3D. Управляется клавишами WASD через Input Map. Инстансируется на уровень.

## Скрипты

Scripts/States/State.cs — абстрактный базовый класс состояния. Объявляет методы Enter, Process, Exit и хранит ссылки на Guard и StateMachine. От него наследуются все конкретные состояния.

Scripts/Components/StateMachine.cs — контекст паттерна State. Хранит CurrentState, реализует ChangeState (вызывает Exit старого состояния, затем Enter нового), эмитит сигнал OnStateChanged с именем нового состояния. В _Process делегирует вызов текущему состоянию.

Scripts/States/PatrolState.cs — состояние патрулирования. Охранник обходит маршрут по точкам PatrolPoints. При обнаружении игрока в радиусе DetectionRadius переходит в SuspiciousState. Визуал: зелёный цвет.

Scripts/States/SuspiciousState.cs — состояние подозрения. Охранник стоит на месте и ждёт SuspicionTime секунд, пока игрок в радиусе. Если игрок ушёл — возврат в PatrolState. Если продержался — переход в ChaseState. Визуал: жёлтый цвет.

Scripts/States/ChaseState.cs — состояние преследования. Охранник бежит к последней известной позиции игрока (LastKnownTargetPosition). Если игрок вне радиуса LoseTargetRadius дольше LoseTargetTime — переход в SearchState. Визуал: красный цвет.

Scripts/States/SearchState.cs — состояние поиска. Охранник идёт к последней известной позиции игрока и осматривается. Если снова видит игрока — переход в ChaseState. По истечении SearchDuration — переход в ReturnState. Визуал: оранжевый цвет.

Scripts/States/ReturnState.cs — состояние возврата. Охранник идёт к ближайшей точке патруля (SetNearestPatrolIndex). По достижении — переход в PatrolState. Если по пути замечает игрока — переход в SuspiciousState. Визуал: серый цвет.

Scripts/Guard/Guard.cs — сущность-охранник. В _Ready() находит компоненты, подписывается на сигналы StateMachine.OnStateChanged и CatchArea.BodyEntered, запускает стартовое состояние PatrolState. Обрабатывает поимку игрока: отключает CatchArea, ждёт CatchDelay и перезагружает сцену. Метод SetMeshColor меняет цвет меша для визуальной обратной связи.

Scripts/Components/VisionComponent.cs — компонент зрения. Определяет, видит ли охранник цель, по радиусам DetectionRadius и LoseTargetRadius. Хранит LastKnownTargetPosition — последнюю позицию, где цель была в радиусе обнаружения.

Scripts/Components/MovementComponent.cs — компонент движения. Перемещает CharacterBody3D к точке (MoveTo) и обходит маршрут по точкам PatrolPoints (MoveAlongPatrol). Учитывает гравитацию, скорости для каждого состояния (PatrolSpeed, ChaseSpeed, SearchSpeed, ReturnSpeed).

Scripts/Components/AlertComponent.cs — компонент уровня тревоги. Хранит CurrentLevel (числовой уровень 0/1/2) и эмитит сигнал OnLevelChanged при изменении. Пороговые значения PatrolLevel, SuspiciousLevel, ChaseLevel настраиваются через Export.

Scripts/Components/Player.cs — тестовый игрок. Движение по плоскости через Input Map (move_left, move_right, move_forward, move_back). Учитывает гравитацию.

## Запуск

1. Установить Godot 4.7 (версия с поддержкой .NET / C#).
2. Открыть project.godot в Godot.
3. Убедиться, что Project Settings -> Application -> Run -> Main Scene = res://Scenes/TestLevel.tscn.
4. Нажать F5.

Требования: .NET SDK, совместимый с Godot 4.7.

## Управление

W / A / S / D — движение игрока.

## Проверка механик

Охранник стартует в PatrolState: зелёный, Label3D показывает PatrolState, обходит PatrolPoint1 -> 2 -> 3 -> 1.

1. Подойти к охраннику в радиус DetectionRadius (10) — переход в SuspiciousState, цвет жёлтый, стоит 2 секунды.
2. Постоять в радиусе 2 секунды — переход в ChaseState, цвет красный, бежит к игроку.
3. Выйти из радиуса LoseTargetRadius (15) на 3 секунды — переход в SearchState, цвет оранжевый, идёт к последней точке, где видел игрока.
4. Пробыть вне радиуса 5 секунд в SearchState — переход в ReturnState, цвет серый, идёт к ближайшей точке патруля.
5. Вернуться в радиус, пока охранник в ReturnState — переход в SuspiciousState.
6. Дойти охраннику до точки маршрута в ReturnState — переход в PatrolState, цвет зелёный.
7. Коснуться охранника (радиус CatchArea = 1.2) — Label3D показывает Caught!, через 0.3 секунды сцена перезагружается.

Проверка отсутствия тупиковых состояний: у всех состояний есть выход — по расстоянию (Patrol, Suspicious, Return), по времени (Suspicious, Chase, Search) или по событию (CatchArea).

## Расширение под экзаменационный проект («Система стелса и уровней тревоги»)

FSM и компоненты спроектированы так, чтобы на экзамене добавлять функциональность
без переписывания:

VisionComponent — добавить угол обзора, raycast LOS (линия видимости), шум от бегущего игрока.

AlertComponent — добавить DecayRate (затухание уровня), глобальный уровень тревоги на уровне, несколько источников.

StateMachine — переиспользовать для других типов сущностей (камеры, турели, NPC), не трогая ядро.

Состояния — добавить InvestigateState, CombatState, FleeState, IdleState.

Guard.tscn — инстансировать несколько раз на уровень; каждый инстанс получает собственные компоненты и состояние.

CatchArea — расширить обработчик OnCatchAreaBodyEntered: глобальная тревога, переход к поражению, взаимодействие с другими охранниками.
