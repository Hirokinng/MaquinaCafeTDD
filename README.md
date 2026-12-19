# MaquinaCafeTDD

Ejercicio de **Desarrollo Guiado por Pruebas (TDD)** en C#: una máquina de café que administra vasos (pequeño, mediano y grande), café y azúcar.

## Estructura

- `MaquinaCafe/`: biblioteca con el dominio (`MaquinaDeCafe`, `Cafetera`, `Vaso`, `Azucarero`).
- `MaquinaCafe.Tests/`: pruebas unitarias con MSTest.

## Reglas de negocio

`MaquinaDeCafe.GetVasoDeCafe(vaso, cantidadDeVasos, cantidadDeAzucar)` devuelve:

| Resultado | Cuándo |
|---|---|
| `Felicitaciones` | Hay vasos, café y azúcar suficientes; se descuentan los insumos. |
| `No hay Vasos` | El vaso no existe o no alcanzan los vasos. |
| `No hay Cafe` | No alcanza el café (`contenido del vaso × cantidad`). |
| `No hay Azucar` | No alcanza el azúcar. |
| `Cantidad invalida` | Vasos ≤ 0 o azúcar negativa. No se modifica el inventario. |

Si falta algún insumo, el inventario no cambia.

## Cómo ejecutar las pruebas

Requisitos: [.NET SDK 8](https://dotnet.microsoft.com/download) o superior.

```bash
dotnet test MaquinaCafe.sln
```

## Enfoque TDD

Cada comportamiento se escribió primero como prueba (rojo), luego se implementó lo mínimo para pasarla (verde) y por último se refactorizó. Las pruebas cubren casos felices y de borde: cantidades exactas, insumos insuficientes, tipos de vaso desconocidos o nulos y cantidades inválidas.

## Integración continua

GitHub Actions compila y ejecuta las pruebas en cada push y pull request (`.github/workflows/ci.yml`).
