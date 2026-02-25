# Задача 1: DI/IoC — Прибираємо жорстку залежність

## Що було не так

```csharp
// ❌ АНТИПАТЕРН: Tight Coupling
public class Service {
    public string Execute() {
        var repo = new Repo(); // Service сам собі створює залежність
        ...
    }
}
```

**Проблеми:**
- `Service` намертво прив'язаний до `Repo` — змінити реалізацію неможливо без правки `Service`
- Юніт-тест не може підставити мок — доведеться тягнути реальний `Repo`
- Порушено принципи **DIP** (Dependency Inversion) та **OCP** (Open/Closed)

---

## Що зробили

### Крок 1 — Виділили інтерфейс `IRepo`

```csharp
public interface IRepo {
    List<string> GetData();
}
```

Тепер `Service` залежить від контракту, а не від реалізації.

### Крок 2 — Constructor Injection у `Service`

```csharp
public class Service {
    private readonly IRepo _repo;

    public Service(IRepo repo) { // ← залежність приходить ззовні
        _repo = repo;
    }
}
```

### Крок 3 — Три реалізації репозиторію

| Клас | Призначення |
|---|---|
| `InMemoryRepo` | Дані в пам'яті. Швидко, підходить для демо і тестів |
| `FileRepo` | Читає рядки з текстового файлу |
| `MockRepo` | Тестовий мок з лічильником викликів |

---

## Ключові принципи

### Dependency Inversion Principle (DIP)
> Модулі верхнього рівня (`Service`) не залежать від модулів нижнього рівня (`Repo`). Обидва залежать від **абстракції** (`IRepo`).

### Inversion of Control (IoC)
> `Service` більше **не контролює** створення своїх залежностей. Контроль передано зовнішньому коду — **Composition Root** (`Main`).

### Constructor Injection
> Єдиний рекомендований спосіб DI для обов'язкових залежностей. Робить залежності явними і об'єкт завжди у валідному стані.

---

## Як тепер виглядає тест (псевдокод)

```csharp
// ✅ Без DI — неможливо. З DI — тривіально:
var mock = new MockRepo("a", "b", "c");
var service = new Service(mock);

var result = service.Execute();

Assert.Equal("Processed 3 items", result);
Assert.Equal(1, mock.CallCount); // перевіряємо, що метод був викликаний
```

---

## Composition Root

Єдине місце, де вирішується *яка* реалізація підставляється — це `Main()` або контейнер DI (Microsoft.Extensions.DependencyInjection, Autofac тощо):

```csharp
// Ручний DI (без контейнера):
var service = new Service(new FileRepo("data.txt"));

// З контейнером (ASP.NET Core):
services.AddScoped<IRepo, FileRepo>();
services.AddScoped<Service>();
```

---

## Діаграма залежностей

```
До рефакторингу:
  Service ──────────► Repo
  (конкретний клас)

Після рефакторингу:
  Service ──────────► «interface» IRepo
                            ▲
               ┌────────────┼────────────┐
          InMemoryRepo   FileRepo    MockRepo
```

> **Правило:** стрілки залежностей вказують на абстракцію, а не на реалізацію. Додавання нової реалізації (наприклад, `DatabaseRepo`) не потребує жодних змін у `Service`.
