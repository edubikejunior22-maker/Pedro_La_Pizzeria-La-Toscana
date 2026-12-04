# Pizzería La Toscana

## 1. Datos del Estudiante y Asignatura

* Nombre: Pedro Yunior Edubique Hernández
* Matrícula: (2025-1422)
* Asignatura: Programación Básica
* Actividad:  Pizzeria La Toscada 
* Profesor: Gamalier Reyes del Carmen

## 2. Descripción del Programa

Aplicación de escritorio desarrollada en C# (Windows Forms) para registrar los pedidos de la pizzería La Toscana. El sistema captura los datos del cliente, el tamaño de la pizza, los ingredientes extra y el tipo de entrega, y calcula el subtotal, el descuento, el recargo y el total a pagar. Los controles están organizados con `Panel` y `GroupBox`.

## 3. Datos de Entrada

Para operar el sistema, el usuario debe ingresar los siguientes datos a través de la interfaz gráfica:

* Datos del Cliente (`grpCliente`):
   * Nombre completo: Texto ingresado en `txtNombre`.
   * Teléfono: Texto ingresado en `txtTelefono`.
   * Cantidad de pizzas: Valor numérico entre 1 y 20 seleccionado en `nudCantidad`.
* Tamaño de la pizza (`grpTamano`): Selección de un tamaño entre `rbPersonal`, `rbMediana` o `rbFamiliar`.
* Ingredientes extra (`grpExtras`): Selección opcional de `chkQueso`, `chkPepperoni` y `chkVegetales`. Este grupo permanece deshabilitado hasta que se elige un tamaño.
* Tipo de entrega (`grpEntrega`): Selección entre `rbLlevar` (para llevar), `rbDomicilio` (a domicilio) o `rbLocal` (en el local).

## 4. Proceso

El programa ejecuta las siguientes validaciones y cálculos matemáticos:

1. Validación de Campos: Al presionar `btnCalcular` verifica que el nombre y el teléfono no estén vacíos y que se haya seleccionado un tamaño y un tipo de entrega. Si falta algún dato, muestra un `MessageBox`.
2. Precio por Tamaño:
   * Personal RD$ 250.00 · Mediana RD$ 450.00 · Familiar RD$ 700.00.
3. Ingredientes Extra (por pizza):
   * Queso extra RD$ 80.00 · Pepperoni RD$ 100.00 · Vegetales RD$ 60.00.
4. Cálculo del Subtotal:
   * `Subtotal = (Precio del Tamaño + Ingredientes Extra) × Cantidad`
5. Cálculo de Descuento y Recargo según la Entrega:
   * Para llevar: descuento del 5% (`Subtotal × 0.05`).
   * A domicilio: recargo fijo de RD$ 150.00.
   * En el local: sin cambio.
6. Cálculo del Total:
   * `Total = Subtotal - Descuento + Recargo`

## 5. Salida

El sistema muestra los resultados en el panel `pnlResumen`, que permanece oculto hasta que se realiza un cálculo válido. Los valores se muestran en moneda `RD$` con dos decimales:

* Subtotal (`lblSubtotal`): Costo de las pizzas con sus extras.
* Descuento (`lblDescuento`): Monto descontado si la entrega es para llevar.
* Recargo (`lblRecargo`): Monto cobrado si la entrega es a domicilio.
* Total (`lblTotal`): Monto final a pagar por el cliente.
* Calcular (`btnCalcular`): Valida y calcula el pedido.
* Limpiar (`btnLimpiar`): Borra los datos y devuelve el formulario a su estado inicial.
* Salir (`btnSalir`): Pide confirmación con un `MessageBox` antes de cerrar.

## 6. Capturas de Pantalla del Programa en Ejecución

<img width="947" height="958" alt="image" src="https://github.com/user-attachments/assets/a8b10898-b24b-4e36-af9a-b7b535ddebe1" />

<img width="945" height="970" alt="image" src="https://github.com/user-attachments/assets/930aa536-3b2d-4985-a581-e6d4b8d66298" />

<img width="951" height="967" alt="image" src="https://github.com/user-attachments/assets/6c4d5f0f-8414-4953-b766-e19f63bb0b96" />





