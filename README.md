# Hotel Brisas del Este - Reservas

Esta es una aplicación de reservas del Hotel Brisas del Este, diseñada para registrar a los huéspedes mediante su nombre, número de habitación, tipo de tarifas, teléfono, y la cantidad de noches que el huesped desea pasar.

> [!IMPORTANT]
> **NOTA:** Se recomienda descargar el repositorio usando `git clone`
## Datos del Autor

* **Nombre:** Andy Williams Rijo Báez
* **Matrícula:** 2025-0114

## Datos de Entrada

* **Huésped (`txtHuesped`):** Nombre completo del cliente (solo letras y espacios, campo obligatorio).
* **Teléfono (`txtTelefono`):** Número telefónico de contacto de 10 dígitos (se permiten guiones, por ejemplo `809-555-0100`).
* **Habitación (`txtHabitacion`):** Número entero de habitación comprendido entre `101` y `120`.
* **Tipo de Habitación (`cboTipo`):** Categoría seleccionada (`Sencilla`, `Doble` o `Suite`).
* **Noches (`txtNoches`):** Cantidad de noches de estadía (número entero entre `1` y `30`).

## Proceso

1. **Validación de campos:** Se verifica cada entrada mediante `ErrorProvider`. Si existe algún dato inválido o vacío, se muestran las alertas correspondientes y se detiene el registro con un mensaje de error.
2. **Confirmaciones de flujo:**
   * Si la estadía supera las `15` noches, se solicita autorización de gerencia mediante un cuadro de advertencia (`Warning`).
   * Se solicita confirmación (`Question`) antes de procesar la reserva.
3. **Cálculo de tarifas y descuentos:**
   * **Tarifas por noche:** Sencilla (`RD$ 2,000.00`), Doble (`RD$ 3,200.00`) y Suite (`RD$ 5,500.00`).
   * **Importe base:** `Tarifa × Noches`. Si la reserva es de `5` noches o más, se aplica un `10%` de descuento sobre el importe.
   * **ITBIS y Total:** Se calcula el `18%` de ITBIS sobre el importe resultante y se suma para obtener el total a pagar (`Total = Importe + ITBIS`).
4. **Actualización de estado:** Se incrementa el contador de reservas, se suma el total al acumulador de ingresos, se desactiva el botón **Registrar** hasta iniciar una **Nueva reserva** y se muestra un mensaje informativo con el resumen de la habitación y el monto final.

## Datos de Salida

* **Detalle de la reserva (`lblImporte`):** Muestra el importe calculado, el monto del ITBIS y el total a pagar formateados en pesos dominicanos (`RD$`).
* **Acumulado general (`lblReservas`):** Muestra la cantidad total de reservas registradas junto con el total de ingresos acumulados.
* **Alertas y confirmaciones (`MessageBox`):** Mensajes de error de validación, advertencia por estadía larga, confirmación de registro/salida y notificación final de reserva completada.

## Capturas de Pantalla

### 1. Validaciones con ErrorProvider
<img width="789" height="299" alt="image" src="https://github.com/user-attachments/assets/ccadf47c-112e-4f34-97b6-a3c4e99cd5b1" />


### 2. Registro y cálculos
<img width="795" height="294" alt="image" src="https://github.com/user-attachments/assets/cb0dd828-23db-4e79-a02e-175b92dffa70" />


### 3. Advertencia al seleccionar mas de 15 noches
<img width="796" height="298" alt="image" src="https://github.com/user-attachments/assets/a9de9ba4-bdf1-4605-9126-ce10ed1ecfa5" />

