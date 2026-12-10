# Control de inventario


Nombre: Wilson Alejandro Abreu Santana
Matrícula:2025-2391
Profesor: Gamalier Reyes del Carmen
Proyecto: Control de inventario 

 Descripción general

Se bloquean los campos base para evitar sobrescribirlos accidentalmente durante los movimientos.
 Se actualizan en pantalla la existencia actual (lblExistenciaActual) y el valor del inventario (lblValorInventario = existencia × costo).
 Se aplican movimientos de Entrada (rbtEntrada) o Salida (rbtSalida) ingresando la cantidad en txtMovimiento y pulsando Aplicar.
 Si tras una salida la existencia queda menor o igual al stock mínimo (existenciaActual <= minimoActual) se muestra una advertencia indicando que se debe reponer el producto.
 El botón Nuevo Producto limpia el formulario, reinicia el estado y habilita nuevamente los campos base.
 El botón Salir solicita confirmación (Sí / No) antes de cerrar la aplicación.



## Proceso

1. Validar los campos del producto al hacer clic en Registrar (btnRegistr). Si hay errores, marcarlos con errorProvider1 y mostrar un MessageBox de error.
2. Si el registro es válido, guardar costo, existencia y mínimo, bloquear los campos base y actualizar el resumen en pantalla.
3. Al hacer clic en **Aplicar** (btnAplicar), validar que exista un producto registrado y que el movimiento sea válido.
4. En caso de **Salida**, pedir confirmación (Sí / No) y verificar que haya suficiente existencia; luego restar unidades. En Entrada, sumar unidades.
5. Recalcular la existencia actual y el valor del inventario (RD$), mostrar el aviso correspondiente y alertar si la existencia llegó al mínimo o quedó por debajo.

Salida y pruebas realizadas

Prueba 1 — Registro válido: se registra el producto 102 (Aceite), se bloquean los campos base y el resumen muestra Existencia actual: 10 y Valor del inventario: RD$6,000.00.
Prueba 2 — Salida de 7 unidades: se selecciona Salida, se ingresa 7, se confirma Si y la existencia baja a 3 (RD$1,800.00). Como 3 <,4, se muestra la advertencia de reposición.
Prueba 3 — Entrada de 5 unidades: se selecciona Entrada, se ingresa 5 y la existencia sube a 8 (RD$4,800.00, sin alerta de reposición porque supera el mínimo.
Prueba 4 — Salida inválida (25 unidades): se intenta aplicar una salida de 25 cuando solo hay 8 unidades; errorProvider1 marca el error y se muestra el MessageBox de error sin alterar la existencia (8).

Capturas de pantalla;

Registro del producto y bloqueo de campos:
 <img width="1917" height="1078" alt="Parcial1" src="https://github.com/user-attachments/assets/a50a62a8-10d9-449f-b3ca-01f63c87fcc8" />


Salida de 7 unidades y alerta de reposición:
 <img width="1917" height="1078" alt="parcial2" src="https://github.com/user-attachments/assets/5e5c21f9-28e4-44eb-9eb8-c496589d8ad4" />


Entrada de 5 unidades:
  <img width="1917" height="1078" alt="parcial3" src="https://github.com/user-attachments/assets/4cfebaf8-4bb2-4bc8-a945-49ee4e6cd5fc" />

Error por salida mayor a la existencia:
<img width="1917" height="1078" alt="parcial 4" src="https://github.com/user-attachments/assets/7e3d87cb-b3e3-4bbf-a1dc-a824b040246f" />
