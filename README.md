# Perceptrón

API en C# con una sola neurona. No aprende: los pesos están fijos en `Perceptron.cs`. Recibe visitas y clics, hace una suma ponderada y responde 1 o 0.

Cada entrada se multiplica por su peso. Las visitas pesan `0.6` y los clics `0.4`. Esos dos aportes se suman. Si la suma llega a `5`, la respuesta es **1**. Si se queda debajo, la respuesta es **0**.

```mermaid
flowchart LR
    V[visitas] --> PV["× 0.6"]
    C[clics] --> PC["× 0.4"]
    PV --> S[suma]
    PC --> S
    S --> D{"suma ≥ 5"}
    D -->|sí| Uno[1]
    D -->|no| Cero[0]
```

Con el ejemplo de Python, 6 visitas y 4 clics:

| Entrada | Valor | Peso | Aporte |
|---|---:|---:|---:|
| visitas | 6 | 0.6 | 3.6 |
| clics | 4 | 0.4 | 1.6 |
| suma | | | **5.2** |

`5.2` pasa el umbral, así que la activación es **1**. Con 2 visitas y 1 clic la suma es `1.6` y la activación es **0**. En el umbral exacto, por ejemplo 5 y 5 (`3.0 + 2.0 = 5.0`), también responde **1**.

`GET /perceptron` muestra esta fórmula en texto plano. `POST /evaluar` la corre con los números que le mandes.

## Cómo correrla

Requiere el SDK de .NET 7.

```bash
cd perceptron
dotnet run
```

Abre [http://localhost:5227/swagger](http://localhost:5227/swagger).

## Endpoints

| Método | Ruta | Qué devuelve |
|---|---|---|
| `GET` | `/perceptron` | Pesos, suma y umbral, en texto plano. |
| `POST` | `/evaluar` | `activacion` 1 o 0, y la `sumaPonderada`. |

```http
POST /evaluar
Content-Type: application/json

{ "visitas": 6, "clics": 4 }
```

`visitas` y `clics` son obligatorios y tienen que ser números mayores o iguales a 0.

## Código

| Archivo | Rol |
|---|---|
| `Perceptron.cs` | Pesos, suma ponderada y activación. |
| `Contratos.cs` | La petición y la respuesta. |
| `Program.cs` | Publica los endpoints. |
