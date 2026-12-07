using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace VisualizadorEstructuras
{
    public class Form1 : Form
    {
        // Estructuras utilizadas en los seis módulos
        private Stack<string> pila = new Stack<string>();
        private Queue<string> cola = new Queue<string>();

        private class NodoLista
        {
            public int Dato;
            public NodoLista Siguiente;
            public NodoLista(int dato) { Dato = dato; }
        }
        private NodoLista cabeza;

        private class NodoArbol
        {
            public int Dato;
            public NodoArbol Izquierda, Derecha;
            public NodoArbol(int dato) { Dato = dato; }
        }
        private NodoArbol raiz;

        private List<int> numerosOrden = new List<int>();
        private List<int> numerosBusqueda = new List<int>();

        private TextBox txtPila, txtCola, txtLista, txtArbol, txtOrden, txtBusqueda;
        private ListBox lstPila, lstCola, lstLista, lstArbol, lstOrden, lstBusqueda;

        public Form1()
        {
            Text = "Visualizador interactivo de estructuras de datos y algoritmos";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1050, 720);
            MinimumSize = new Size(900, 600);
            BackColor = Color.FromArgb(245, 248, 246);
            Font = new Font("Segoe UI", 10);

            Label encabezado = new Label();
            encabezado.Text = "VISUALIZADOR DE ESTRUCTURAS DE DATOS Y ALGORITMOS";
            encabezado.Dock = DockStyle.Top;
            encabezado.Height = 58;
            encabezado.TextAlign = ContentAlignment.MiddleCenter;
            encabezado.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            encabezado.ForeColor = Color.DarkGreen;
            Controls.Add(encabezado);

            TabControl pestañas = new TabControl();
            pestañas.Dock = DockStyle.Fill;
            pestañas.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            Controls.Add(pestañas);
            pestañas.BringToFront();

            pestañas.TabPages.Add(CrearPila());
            pestañas.TabPages.Add(CrearCola());
            pestañas.TabPages.Add(CrearLista());
            pestañas.TabPages.Add(CrearArbol());
            pestañas.TabPages.Add(CrearOrdenamiento());
            pestañas.TabPages.Add(CrearBusqueda());
        }

        private TabPage NuevaPagina(string nombre, string explicacion)
        {
            TabPage pagina = new TabPage(nombre);
            pagina.BackColor = Color.White;

            Label info = new Label();
            info.Text = explicacion;
            info.Dock = DockStyle.Top;
            info.Height = 48;
            info.Padding = new Padding(12);
            info.ForeColor = Color.DarkSlateGray;
            pagina.Controls.Add(info);
            return pagina;
        }

        private FlowLayoutPanel PanelControles(TabPage pagina)
        {
            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.FlowDirection = FlowDirection.TopDown;
            panel.WrapContents = false;
            panel.AutoScroll = true;
            panel.Padding = new Padding(15);
            pagina.Controls.Add(panel);
            panel.BringToFront();
            return panel;
        }

        private TextBox NuevaEntrada(FlowLayoutPanel panel, string etiqueta, out TextBox caja)
        {
            Label lbl = new Label();
            lbl.Text = etiqueta;
            lbl.Width = 900;
            lbl.Height = 25;
            panel.Controls.Add(lbl);

            caja = new TextBox();
            caja.Width = 280;
            panel.Controls.Add(caja);
            return caja;
        }

        private Button Boton(FlowLayoutPanel panel, string texto, Action accion)
        {
            Button b = new Button();
            b.Text = texto;
            b.Width = 175;
            b.Height = 36;
            b.Margin = new Padding(3, 5, 8, 5);
            b.BackColor = Color.FromArgb(224, 239, 229);
            b.FlatStyle = FlatStyle.Flat;
            b.Click += (s, e) => accion();
            panel.Controls.Add(b);
            return b;
        }

        private ListBox NuevaLista(FlowLayoutPanel panel, out ListBox lista)
        {
            Label lbl = new Label();
            lbl.Text = "Resultado / pasos:";
            lbl.Width = 900;
            lbl.Height = 25;
            panel.Controls.Add(lbl);

            lista = new ListBox();
            lista.Width = 900;
            lista.Height = 280;
            lista.Font = new Font("Consolas", 10);
            panel.Controls.Add(lista);
            return lista;
        }

        // -------------------- 1. PILAS --------------------
        private TabPage CrearPila()
        {
            TabPage pagina = NuevaPagina("1. Pilas", "LIFO: el último elemento en entrar es el primero en salir.");
            FlowLayoutPanel p = PanelControles(pagina);
            NuevaEntrada(p, "Elemento:", out txtPila);

            Boton(p, "Insertar (Push)", () => {
                if (txtPila.Text.Trim() == "") { Mensaje("Escriba un elemento."); return; }
                pila.Push(txtPila.Text.Trim());
                txtPila.Clear(); MostrarPila();
            });
            Boton(p, "Retirar (Pop)", () => {
                if (pila.Count == 0) { Mensaje("La pila está vacía."); return; }
                string sale = pila.Pop();
                MostrarPila();
                lstPila.Items.Insert(0, "Se retiró: " + sale);
            });
            Boton(p, "Consultar tope", () => {
                lstPila.Items.Insert(0, pila.Count == 0 ? "La pila está vacía." : "Tope: " + pila.Peek());
            });
            Boton(p, "¿Está vacía?", () => lstPila.Items.Insert(0, pila.Count == 0 ? "Sí, está vacía." : "No está vacía."));
            Boton(p, "Prueba obligatoria A, B, C", () => {
                pila.Clear(); pila.Push("A"); pila.Push("B"); pila.Push("C");
                MostrarPila();
                string sale = pila.Pop();
                lstPila.Items.Insert(0, "Prueba: salió " + sale + "; nuevo tope: " + pila.Peek());
            });
            NuevaLista(p, out lstPila);
            return pagina;
        }

        private void MostrarPila()
        {
            lstPila.Items.Clear();
            lstPila.Items.Add("Elementos desde el tope:");
            foreach (string dato in pila) lstPila.Items.Add(dato);
            lstPila.Items.Add("Cantidad: " + pila.Count);
        }

        // -------------------- 2. COLAS --------------------
        private TabPage CrearCola()
        {
            TabPage pagina = NuevaPagina("2. Colas", "FIFO: el primer elemento en entrar es el primero en salir.");
            FlowLayoutPanel p = PanelControles(pagina);
            NuevaEntrada(p, "Elemento:", out txtCola);

            Boton(p, "Encolar", () => {
                if (txtCola.Text.Trim() == "") { Mensaje("Escriba un elemento."); return; }
                cola.Enqueue(txtCola.Text.Trim());
                txtCola.Clear(); MostrarCola();
            });
            Boton(p, "Desencolar", () => {
                if (cola.Count == 0) { Mensaje("La cola está vacía."); return; }
                string sale = cola.Dequeue();
                MostrarCola();
                lstCola.Items.Insert(0, "Se atendió: " + sale);
            });
            Boton(p, "Consultar frente", () => {
                lstCola.Items.Insert(0, cola.Count == 0 ? "La cola está vacía." : "Frente: " + cola.Peek());
            });
            Boton(p, "¿Está vacía?", () => lstCola.Items.Insert(0, cola.Count == 0 ? "Sí, está vacía." : "No está vacía."));
            Boton(p, "Prueba obligatoria A, B, C", () => {
                cola.Clear(); cola.Enqueue("A"); cola.Enqueue("B"); cola.Enqueue("C");
                MostrarCola();
                string sale = cola.Dequeue();
                lstCola.Items.Insert(0, "Prueba: salió " + sale + "; nuevo frente: " + cola.Peek());
            });
            NuevaLista(p, out lstCola);
            return pagina;
        }

        private void MostrarCola()
        {
            lstCola.Items.Clear();
            lstCola.Items.Add("Frente -> " + string.Join(" | ", cola) + " <- Final");
            lstCola.Items.Add("Cantidad: " + cola.Count);
        }

        // -------------------- 3. LISTA ENLAZADA --------------------
        private TabPage CrearLista()
        {
            TabPage pagina = NuevaPagina("3. Listas enlazadas", "Lista simplemente enlazada: cada nodo guarda un dato y la referencia al siguiente.");
            FlowLayoutPanel p = PanelControles(pagina);
            NuevaEntrada(p, "Número entero:", out txtLista);

            Boton(p, "Insertar al final", () => {
                int n;
                if (!int.TryParse(txtLista.Text, out n)) { Mensaje("Ingrese un número entero."); return; }
                InsertarLista(n); txtLista.Clear(); MostrarLista();
            });
            Boton(p, "Eliminar por valor", () => {
                int n;
                if (!int.TryParse(txtLista.Text, out n)) { Mensaje("Ingrese un número entero."); return; }
                if (EliminarLista(n)) lstLista.Items.Insert(0, "Se eliminó " + n + ".");
                else lstLista.Items.Insert(0, "El valor " + n + " no existe.");
                MostrarLista();
            });
            Boton(p, "Recorrer lista", MostrarLista);
            Boton(p, "Prueba obligatoria 10, 20, 30", () => {
                cabeza = null; InsertarLista(10); InsertarLista(20); InsertarLista(30);
                EliminarLista(20); MostrarLista();
                lstLista.Items.Insert(0, "Prueba: se eliminó 20; 10 apunta a 30.");
            });
            NuevaLista(p, out lstLista);
            return pagina;
        }

        private void InsertarLista(int dato)
        {
            NodoLista nuevo = new NodoLista(dato);
            if (cabeza == null) { cabeza = nuevo; return; }
            NodoLista actual = cabeza;
            while (actual.Siguiente != null) actual = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        private bool EliminarLista(int dato)
        {
            if (cabeza == null) return false;
            if (cabeza.Dato == dato) { cabeza = cabeza.Siguiente; return true; }
            NodoLista actual = cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Dato != dato)
                actual = actual.Siguiente;
            if (actual.Siguiente == null) return false;
            actual.Siguiente = actual.Siguiente.Siguiente;
            return true;
        }

        private void MostrarLista()
        {
            lstLista.Items.Clear();
            if (cabeza == null) { lstLista.Items.Add("La lista está vacía."); return; }
            NodoLista actual = cabeza;
            while (actual != null)
            {
                string enlace = actual.Siguiente == null ? "NULL (final)" : actual.Siguiente.Dato.ToString();
                lstLista.Items.Add("Nodo " + actual.Dato + " -> " + enlace);
                actual = actual.Siguiente;
            }
        }

        // -------------------- 4. ARBOLES --------------------
        private TabPage CrearArbol()
        {
            TabPage pagina = NuevaPagina("4. Árboles", "Árbol binario de búsqueda. Los valores menores van a la izquierda y los mayores a la derecha. Los duplicados se ignoran.");
            FlowLayoutPanel p = PanelControles(pagina);
            NuevaEntrada(p, "Número entero:", out txtArbol);

            Boton(p, "Insertar número", () => {
                int n;
                if (!int.TryParse(txtArbol.Text, out n)) { Mensaje("Ingrese un número entero."); return; }
                if (ExisteArbol(raiz, n)) { Mensaje("Ese número ya existe; los duplicados se ignoran."); return; }
                raiz = InsertarArbol(raiz, n); txtArbol.Clear(); MostrarArbol();
            });
            Boton(p, "Recorrido inorden", () => {
                lstArbol.Items.Clear();
                List<int> valores = new List<int>(); Inorden(raiz, valores);
                lstArbol.Items.Add("Inorden: " + string.Join(", ", valores));
            });
            Boton(p, "Prueba obligatoria", () => {
                raiz = null;
                int[] datos = { 50, 30, 70, 20, 40 };
                foreach (int n in datos) raiz = InsertarArbol(raiz, n);
                MostrarArbol();
                List<int> valores = new List<int>(); Inorden(raiz, valores);
                lstArbol.Items.Insert(0, "Prueba inorden: " + string.Join(", ", valores));
            });
            NuevaLista(p, out lstArbol);
            return pagina;
        }

        private NodoArbol InsertarArbol(NodoArbol nodo, int dato)
        {
            if (nodo == null) return new NodoArbol(dato);
            if (dato < nodo.Dato) nodo.Izquierda = InsertarArbol(nodo.Izquierda, dato);
            else if (dato > nodo.Dato) nodo.Derecha = InsertarArbol(nodo.Derecha, dato);
            return nodo;
        }

        private bool ExisteArbol(NodoArbol nodo, int dato)
        {
            if (nodo == null) return false;
            if (nodo.Dato == dato) return true;
            if (dato < nodo.Dato) return ExisteArbol(nodo.Izquierda, dato);
            return ExisteArbol(nodo.Derecha, dato);
        }

        private void Inorden(NodoArbol nodo, List<int> valores)
        {
            if (nodo == null) return; // Caso base de la recursividad
            Inorden(nodo.Izquierda, valores);
            valores.Add(nodo.Dato);
            Inorden(nodo.Derecha, valores);
        }

        private void MostrarArbol()
        {
            lstArbol.Items.Clear();
            if (raiz == null) { lstArbol.Items.Add("El árbol está vacío."); return; }
            MostrarRamas(raiz, "", true);
        }

        private void MostrarRamas(NodoArbol nodo, string espacio, bool ultimo)
        {
            if (nodo == null) return;
            lstArbol.Items.Add(espacio + (ultimo ? "└── " : "├── ") + nodo.Dato);
            if (nodo.Izquierda != null) MostrarRamas(nodo.Izquierda, espacio + (ultimo ? "    " : "│   "), nodo.Derecha == null);
            if (nodo.Derecha != null) MostrarRamas(nodo.Derecha, espacio + (ultimo ? "    " : "│   "), true);
        }

        // -------------------- 5. ORDENAMIENTO --------------------
        private TabPage CrearOrdenamiento()
        {
            TabPage pagina = NuevaPagina("5. Ordenamiento", "Método burbuja: compara elementos vecinos e intercambia cuando están en el orden incorrecto.");
            FlowLayoutPanel p = PanelControles(pagina);
            NuevaEntrada(p, "Números separados por coma:", out txtOrden);

            Boton(p, "Ordenar con burbuja", () => {
                List<int> datos;
                if (!LeerNumeros(txtOrden.Text, out datos)) { Mensaje("Ingrese números separados por comas. Ejemplo: 8,3,5,1,9"); return; }
                numerosOrden = new List<int>(datos);
                lstOrden.Items.Clear();
                lstOrden.Items.Add("Arreglo original: " + string.Join(", ", datos));
                int comparaciones = 0;
                for (int i = 0; i < numerosOrden.Count - 1; i++)
                {
                    for (int j = 0; j < numerosOrden.Count - 1 - i; j++)
                    {
                        comparaciones++;
                        if (numerosOrden[j] > numerosOrden[j + 1])
                        {
                            int temporal = numerosOrden[j];
                            numerosOrden[j] = numerosOrden[j + 1];
                            numerosOrden[j + 1] = temporal;
                            lstOrden.Items.Add("Paso: " + string.Join(", ", numerosOrden));
                        }
                    }
                }
                lstOrden.Items.Add("Resultado: " + string.Join(", ", numerosOrden));
                lstOrden.Items.Add("Comparaciones: " + comparaciones);
                lstOrden.Items.Add("Complejidad en peor caso: O(n²).");
            });
            Boton(p, "Prueba obligatoria 8, 3, 5, 1, 9", () => {
                txtOrden.Text = "8,3,5,1,9";
                List<int> datos = new List<int> { 8, 3, 5, 1, 9 };
                numerosOrden = new List<int>(datos);
                lstOrden.Items.Clear();
                lstOrden.Items.Add("Arreglo original: 8, 3, 5, 1, 9");
                for (int i = 0; i < numerosOrden.Count - 1; i++)
                    for (int j = 0; j < numerosOrden.Count - 1 - i; j++)
                        if (numerosOrden[j] > numerosOrden[j + 1])
                        {
                            int t = numerosOrden[j]; numerosOrden[j] = numerosOrden[j + 1]; numerosOrden[j + 1] = t;
                            lstOrden.Items.Add("Paso: " + string.Join(", ", numerosOrden));
                        }
                lstOrden.Items.Add("Resultado: " + string.Join(", ", numerosOrden));
            });
            NuevaLista(p, out lstOrden);
            return pagina;
        }

        // -------------------- 6. BUSQUEDA --------------------
        private TabPage CrearBusqueda()
        {
            TabPage pagina = NuevaPagina("6. Búsqueda", "Búsqueda lineal y binaria. La búsqueda binaria trabaja con datos ordenados.");
            FlowLayoutPanel p = PanelControles(pagina);
            NuevaEntrada(p, "Números separados por coma:", out txtBusqueda);

            Label lblBuscar = new Label();
            lblBuscar.Text = "Número que desea buscar:";
            lblBuscar.Width = 900;
            p.Controls.Add(lblBuscar);
            TextBox buscar = new TextBox();
            buscar.Width = 280;
            p.Controls.Add(buscar);

            Boton(p, "Búsqueda lineal", () => {
                List<int> datos;
                int objetivo;
                if (!LeerNumeros(txtBusqueda.Text, out datos) || !int.TryParse(buscar.Text, out objetivo))
                { Mensaje("Revise los números y el valor que desea buscar."); return; }
                lstBusqueda.Items.Clear();
                int posicion = -1;
                for (int i = 0; i < datos.Count; i++)
                {
                    lstBusqueda.Items.Add("Se revisa posición " + i + ": " + datos[i]);
                    if (datos[i] == objetivo) { posicion = i; break; }
                }
                lstBusqueda.Items.Add(posicion >= 0 ? "Encontrado en posición (índice): " + posicion : "No encontrado.");
            });
            Boton(p, "Búsqueda binaria", () => {
                List<int> datos;
                int objetivo;
                if (!LeerNumeros(txtBusqueda.Text, out datos) || !int.TryParse(buscar.Text, out objetivo))
                { Mensaje("Revise los números y el valor que desea buscar."); return; }
                datos.Sort();
                lstBusqueda.Items.Clear();
                lstBusqueda.Items.Add("Datos ordenados: " + string.Join(", ", datos));
                int izquierda = 0, derecha = datos.Count - 1, posicion = -1;
                while (izquierda <= derecha)
                {
                    int medio = (izquierda + derecha) / 2;
                    lstBusqueda.Items.Add("Se revisa posición " + medio + ": " + datos[medio]);
                    if (datos[medio] == objetivo) { posicion = medio; break; }
                    if (objetivo < datos[medio]) derecha = medio - 1;
                    else izquierda = medio + 1;
                }
                lstBusqueda.Items.Add(posicion >= 0 ? "Encontrado en posición (índice): " + posicion : "No encontrado.");
            });
            Boton(p, "Prueba obligatoria (buscar 8 y 7)", () => {
                List<int> datos = new List<int> { 1, 3, 5, 8, 9 };
                lstBusqueda.Items.Clear();
                lstBusqueda.Items.Add("Arreglo: 1, 3, 5, 8, 9");
                EjecutarLineal(datos, 8, "Lineal - buscar 8");
                EjecutarBinaria(datos, 8, "Binaria - buscar 8");
                EjecutarLineal(datos, 7, "Lineal - buscar 7");
                EjecutarBinaria(datos, 7, "Binaria - buscar 7");
            });
            NuevaLista(p, out lstBusqueda);
            return pagina;
        }

        private void EjecutarLineal(List<int> datos, int objetivo, string titulo)
        {
            lstBusqueda.Items.Add(titulo);
            int pos = -1;
            for (int i = 0; i < datos.Count; i++)
            {
                lstBusqueda.Items.Add("  Revisa índice " + i + ": " + datos[i]);
                if (datos[i] == objetivo) { pos = i; break; }
            }
            lstBusqueda.Items.Add(pos >= 0 ? "  Encontrado en índice " + pos : "  No encontrado.");
        }

        private void EjecutarBinaria(List<int> datos, int objetivo, string titulo)
        {
            lstBusqueda.Items.Add(titulo);
            int izq = 0, der = datos.Count - 1, pos = -1;
            while (izq <= der)
            {
                int medio = (izq + der) / 2;
                lstBusqueda.Items.Add("  Revisa índice " + medio + ": " + datos[medio]);
                if (datos[medio] == objetivo) { pos = medio; break; }
                if (objetivo < datos[medio]) der = medio - 1;
                else izq = medio + 1;
            }
            lstBusqueda.Items.Add(pos >= 0 ? "  Encontrado en índice " + pos : "  No encontrado.");
        }

        private bool LeerNumeros(string texto, out List<int> datos)
        {
            datos = new List<int>();
            string[] partes = texto.Split(',');
            foreach (string parte in partes)
            {
                int n;
                if (!int.TryParse(parte.Trim(), out n)) return false;
                datos.Add(n);
            }
            return datos.Count > 0;
        }

        private void Mensaje(string texto)
        {
            MessageBox.Show(texto, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
