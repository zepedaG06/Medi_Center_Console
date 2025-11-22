using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MEDICENTER
{
    // ============================================================================
    // CLASE PRINCIPAL - PROGRAM
    // ============================================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Menu menuPrincipal = new Menu();
            menuPrincipal.MostrarMenuPrincipal();
        }
    }

    // ============================================================================
    // ENUMERACIONES
    // ============================================================================
    public enum TipoSeguro
    {
        SinSeguro,
        SeguroBasico,
        SeguroCompleto
    }

    [Serializable]
    public enum TipoSangre
    {
        A_Positivo,
        A_Negativo,
        B_Positivo,
        B_Negativo,
        O_Positivo,
        O_Negativo,
        AB_Positivo,
        AB_Negativo
    }

    public enum Genero
    {
        Masculino,
        Femenino,
        Otro
    }

    public enum NivelAcceso
    {
        MedicoGeneral,
        Administrador
    }

    // ============================================================================
    // CLASE BASE - USUARIO
    // ============================================================================
    public class Usuario
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime FechaRegistro { get; set; }

        public Usuario()
        {
            FechaRegistro = DateTime.Now;
        }

        public Usuario(string id, string nombre, string email, string password)
        {
            Id = id;
            Nombre = nombre;
            Email = email;
            Password = password;
            FechaRegistro = DateTime.Now;
        }
    }

    // ============================================================================
    // CLASE PACIENTE
    // ============================================================================
    public class Paciente : Usuario
    {
        public int Edad { get; set; }
        public string Telefono { get; set; }
        public Genero Genero { get; set; }
        public TipoSangre TipoSangre { get; set; }
        public TipoSeguro TipoSeguro { get; set; }
        public string NumeroSeguro { get; set; }
        public string ContactoEmergencia { get; set; }
        public List<RegistroMedico> Historial { get; set; }

        public Paciente() : base()
        {
            Historial = new List<RegistroMedico>();
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║         INFORMACIÓN DEL PACIENTE                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Nombre: {Nombre}");
            Console.WriteLine($"  Email: {Email}");
            Console.WriteLine($"  Edad: {Edad} años");
            Console.WriteLine($"  Teléfono: {Telefono}");
            Console.WriteLine($"  Género: {Genero}");
            Console.WriteLine($"  Tipo de Sangre: {FormatearTipoSangre(TipoSangre)}");
            Console.WriteLine($"  Seguro Médico: {FormatearSeguro(TipoSeguro)}");
            if (!string.IsNullOrEmpty(NumeroSeguro))
                Console.WriteLine($"  Número de Seguro: {NumeroSeguro}");
            Console.WriteLine($"  Contacto Emergencia: {ContactoEmergencia}");
            Console.WriteLine($"  Registros Médicos: {Historial.Count}");
            Console.WriteLine("════════════════════════════════════════════════════");
        }

        private string FormatearTipoSangre(TipoSangre tipo)
        {
            return tipo.ToString().Replace("_Positivo", "+").Replace("_Negativo", "-");
        }

        private string FormatearSeguro(TipoSeguro tipo)
        {
            switch (tipo)
            {
                case TipoSeguro.SinSeguro: return "Sin Seguro";
                case TipoSeguro.SeguroBasico: return "Seguro Básico";
                case TipoSeguro.SeguroCompleto: return "Seguro Completo";
                default: return "No especificado";
            }
        }
    }

    // ============================================================================
    // CLASE PERSONAL HOSPITALARIO
    // ============================================================================
    public class PersonalHospitalario : Usuario
    {
        public string IdHospital { get; set; }
        public NivelAcceso NivelAcceso { get; set; }
        public string Especialidad { get; set; }
        public List<string> PacientesAsignados { get; set; }
        public bool CambioPassword { get; set; }

        public PersonalHospitalario() : base()
        {
            PacientesAsignados = new List<string>();
            CambioPassword = false;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║         INFORMACIÓN DEL PERSONAL                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Nombre: {Nombre}");
            Console.WriteLine($"  Email: {Email}");
            Console.WriteLine($"  Hospital: {IdHospital}");
            Console.WriteLine($"  Nivel de Acceso: {NivelAcceso}");
            if (!string.IsNullOrEmpty(Especialidad))
                Console.WriteLine($"  Especialidad: {Especialidad}");
            Console.WriteLine($"  Pacientes Asignados: {PacientesAsignados.Count}");
            Console.WriteLine("════════════════════════════════════════════════════");
        }
    }

    // ============================================================================
    // CLASE HOSPITAL
    // ============================================================================
    public class Hospital
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public bool EsPublico { get; set; }
        public decimal CostoConsulta { get; set; }
        public List<string> PersonalIds { get; set; }
        public List<string> PacientesAtendidos { get; set; }
        public int PrecisionDiagnostico { get; set; }
        public int TiempoPromedioMin { get; set; }

        public Hospital()
        {
            PersonalIds = new List<string>();
            PacientesAtendidos = new List<string>();
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"\n  [{Id}] {Nombre}");
            Console.WriteLine($"       Tipo: {(EsPublico ? "Hospital Público" : "Hospital Privado")}");
            if (!EsPublico)
                Console.WriteLine($"       Costo Consulta: ${CostoConsulta:F2}");
            Console.WriteLine($"       Precisión: {PrecisionDiagnostico}% | Tiempo: {TiempoPromedioMin} min");
            Console.WriteLine($"       Personal: {PersonalIds.Count} | Pacientes: {PacientesAtendidos.Count}");
        }
    }

    // ============================================================================
    // CLASE REGISTRO MÉDICO
    // ============================================================================
    public class RegistroMedico
    {
        public string IdRegistro { get; set; }
        public string IdPaciente { get; set; }
        public string IdHospital { get; set; }
        public DateTime Fecha { get; set; }
        public List<string> Sintomas { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public bool Confirmado { get; set; }
        public string IdMedico { get; set; }
        public string ObservacionDoctor { get; set; }

        public RegistroMedico()
        {
            Sintomas = new List<string>();
            Fecha = DateTime.Now;
            Confirmado = false;
        }

        public void MostrarRegistro()
        {
            Console.WriteLine("\n────────────────────────────────────────────────────");
            Console.WriteLine($"  ID Registro: {IdRegistro}");
            Console.WriteLine($"  Fecha: {Fecha:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"  Hospital: {IdHospital}");
            Console.WriteLine($"  Síntomas: {string.Join(", ", Sintomas)}");
            Console.WriteLine($"  Diagnóstico: {Diagnostico}");
            if (!string.IsNullOrEmpty(Tratamiento))
                Console.WriteLine($"  Tratamiento: {Tratamiento}");
            Console.WriteLine($"  Estado: {(Confirmado ? "✓ Confirmado" : "⧗ Pendiente")}");
            if (!string.IsNullOrEmpty(IdMedico))
                Console.WriteLine($"  Médico: {IdMedico}");
            if (!string.IsNullOrEmpty(ObservacionDoctor))
                Console.WriteLine($"  Observaciones: {ObservacionDoctor}");
            Console.WriteLine("────────────────────────────────────────────────────");
        }
    }

    // ============================================================================
    // CLASE NODO DE DECISIÓN (ÁRBOL)
    // ============================================================================
    public class DecisionNode
    {
        public string Id { get; set; }
        public string Pregunta { get; set; }
        public string Diagnostico { get; set; }
        public List<DecisionNode> Hijos { get; set; }
        public string RespuestaEsperada { get; set; }

        public DecisionNode(string id, string pregunta)
        {
            Id = id;
            Pregunta = pregunta;
            Hijos = new List<DecisionNode>();
        }

        public DecisionNode(string id, string diagnostico, bool esHoja)
        {
            Id = id;
            Diagnostico = diagnostico;
            Hijos = new List<DecisionNode>();
        }

        public bool EsHoja()
        {
            return !string.IsNullOrEmpty(Diagnostico) && Hijos.Count == 0;
        }

        public void AgregarHijo(DecisionNode hijo)
        {
            Hijos.Add(hijo);
        }
    }

    // ============================================================================
    // GESTOR DE ARCHIVOS BINARIOS (Serialización Manual)
    // ============================================================================
    public class GestorArchivos
    {
        private const string CARPETA_DATOS = "DatosMediCenter";
        private const string CARPETA_HOSPITALES = "DatosMediCenter/Hospitales";

        public GestorArchivos()
        {
            if (!Directory.Exists(CARPETA_DATOS))
                Directory.CreateDirectory(CARPETA_DATOS);
            if (!Directory.Exists(CARPETA_HOSPITALES))
                Directory.CreateDirectory(CARPETA_HOSPITALES);
        }

        // ===== PACIENTES =====
        public void GuardarPacientes(List<Paciente> pacientes)
        {
            string ruta = Path.Combine(CARPETA_DATOS, "pacientes.dat");
            using (BinaryWriter writer = new BinaryWriter(File.Open(ruta, FileMode.Create)))
            {
                writer.Write(pacientes.Count);
                foreach (var p in pacientes)
                {
                    writer.Write(p.Id ?? "");
                    writer.Write(p.Nombre ?? "");
                    writer.Write(p.Email ?? "");
                    writer.Write(p.Password ?? "");
                    writer.Write(p.FechaRegistro.ToBinary());
                    writer.Write(p.Edad);
                    writer.Write(p.Telefono ?? "");
                    writer.Write((int)p.Genero);
                    writer.Write((int)p.TipoSangre);
                    writer.Write((int)p.TipoSeguro);
                    writer.Write(p.NumeroSeguro ?? "");
                    writer.Write(p.ContactoEmergencia ?? "");

                    writer.Write(p.Historial.Count);
                    foreach (var reg in p.Historial)
                    {
                        EscribirRegistroMedico(writer, reg);
                    }
                }
            }
        }

        public List<Paciente> CargarPacientes()
        {
            string ruta = Path.Combine(CARPETA_DATOS, "pacientes.dat");
            if (!File.Exists(ruta))
                return new List<Paciente>();

            try
            {
                List<Paciente> pacientes = new List<Paciente>();
                using (BinaryReader reader = new BinaryReader(File.Open(ruta, FileMode.Open)))
                {
                    int count = reader.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        Paciente p = new Paciente();
                        p.Id = reader.ReadString();
                        p.Nombre = reader.ReadString();
                        p.Email = reader.ReadString();
                        p.Password = reader.ReadString();
                        p.FechaRegistro = DateTime.FromBinary(reader.ReadInt64());
                        p.Edad = reader.ReadInt32();
                        p.Telefono = reader.ReadString();
                        p.Genero = (Genero)reader.ReadInt32();
                        p.TipoSangre = (TipoSangre)reader.ReadInt32();
                        p.TipoSeguro = (TipoSeguro)reader.ReadInt32();
                        p.NumeroSeguro = reader.ReadString();
                        p.ContactoEmergencia = reader.ReadString();

                        int histCount = reader.ReadInt32();
                        for (int j = 0; j < histCount; j++)
                        {
                            p.Historial.Add(LeerRegistroMedico(reader));
                        }

                        pacientes.Add(p);
                    }
                }
                return pacientes;
            }
            catch (Exception)
            {
                // Archivo corrupto o formato antiguo, eliminar y crear nuevo
                File.Delete(ruta);
                return new List<Paciente>();
            }
        }

        // ===== PERSONAL HOSPITALARIO =====
        public void GuardarPersonal(List<PersonalHospitalario> personal)
        {
            string ruta = Path.Combine(CARPETA_DATOS, "personal.dat");
            using (BinaryWriter writer = new BinaryWriter(File.Open(ruta, FileMode.Create)))
            {
                writer.Write(personal.Count);
                foreach (var p in personal)
                {
                    writer.Write(p.Id ?? "");
                    writer.Write(p.Nombre ?? "");
                    writer.Write(p.Email ?? "");
                    writer.Write(p.Password ?? "");
                    writer.Write(p.FechaRegistro.ToBinary());
                    writer.Write(p.IdHospital ?? "");
                    writer.Write((int)p.NivelAcceso);
                    writer.Write(p.Especialidad ?? "");
                    writer.Write(p.CambioPassword);

                    writer.Write(p.PacientesAsignados.Count);
                    foreach (var id in p.PacientesAsignados)
                    {
                        writer.Write(id ?? "");
                    }
                }
            }
        }

        public List<PersonalHospitalario> CargarPersonal()
        {
            string ruta = Path.Combine(CARPETA_DATOS, "personal.dat");
            if (!File.Exists(ruta))
                return new List<PersonalHospitalario>();

            try
            {
                List<PersonalHospitalario> personal = new List<PersonalHospitalario>();
                using (BinaryReader reader = new BinaryReader(File.Open(ruta, FileMode.Open)))
                {
                    int count = reader.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        PersonalHospitalario p = new PersonalHospitalario();
                        p.Id = reader.ReadString();
                        p.Nombre = reader.ReadString();
                        p.Email = reader.ReadString();
                        p.Password = reader.ReadString();
                        p.FechaRegistro = DateTime.FromBinary(reader.ReadInt64());
                        p.IdHospital = reader.ReadString();
                        p.NivelAcceso = (NivelAcceso)reader.ReadInt32();
                        p.Especialidad = reader.ReadString();
                        p.CambioPassword = reader.ReadBoolean();

                        int pacCount = reader.ReadInt32();
                        for (int j = 0; j < pacCount; j++)
                        {
                            p.PacientesAsignados.Add(reader.ReadString());
                        }

                        personal.Add(p);
                    }
                }
                return personal;
            }
            catch (Exception)
            {
                File.Delete(ruta);
                return new List<PersonalHospitalario>();
            }
        }

        // ===== HOSPITALES =====
        public void GuardarHospitales(List<Hospital> hospitales)
        {
            string ruta = Path.Combine(CARPETA_DATOS, "hospitales.dat");
            using (BinaryWriter writer = new BinaryWriter(File.Open(ruta, FileMode.Create)))
            {
                writer.Write(hospitales.Count);
                foreach (var h in hospitales)
                {
                    writer.Write(h.Id ?? "");
                    writer.Write(h.Nombre ?? "");
                    writer.Write(h.EsPublico);
                    writer.Write(h.CostoConsulta);
                    writer.Write(h.PrecisionDiagnostico);
                    writer.Write(h.TiempoPromedioMin);

                    writer.Write(h.PersonalIds.Count);
                    foreach (var id in h.PersonalIds)
                    {
                        writer.Write(id ?? "");
                    }

                    writer.Write(h.PacientesAtendidos.Count);
                    foreach (var id in h.PacientesAtendidos)
                    {
                        writer.Write(id ?? "");
                    }
                }
            }
        }

        public List<Hospital> CargarHospitales()
        {
            string ruta = Path.Combine(CARPETA_DATOS, "hospitales.dat");
            if (!File.Exists(ruta))
                return new List<Hospital>();

            try
            {
                List<Hospital> hospitales = new List<Hospital>();
                using (BinaryReader reader = new BinaryReader(File.Open(ruta, FileMode.Open)))
                {
                    int count = reader.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        Hospital h = new Hospital();
                        h.Id = reader.ReadString();
                        h.Nombre = reader.ReadString();
                        h.EsPublico = reader.ReadBoolean();
                        h.CostoConsulta = reader.ReadDecimal();
                        h.PrecisionDiagnostico = reader.ReadInt32();
                        h.TiempoPromedioMin = reader.ReadInt32();

                        int persCount = reader.ReadInt32();
                        for (int j = 0; j < persCount; j++)
                        {
                            h.PersonalIds.Add(reader.ReadString());
                        }

                        int pacCount = reader.ReadInt32();
                        for (int j = 0; j < pacCount; j++)
                        {
                            h.PacientesAtendidos.Add(reader.ReadString());
                        }

                        hospitales.Add(h);
                    }
                }
                return hospitales;
            }
            catch (Exception)
            {
                File.Delete(ruta);
                return new List<Hospital>();
            }
        }

        // ===== REGISTROS POR HOSPITAL =====
        public void GuardarRegistrosHospital(string idHospital, List<RegistroMedico> registros)
        {
            string ruta = Path.Combine(CARPETA_HOSPITALES, $"{idHospital}_registros.dat");
            using (BinaryWriter writer = new BinaryWriter(File.Open(ruta, FileMode.Create)))
            {
                writer.Write(registros.Count);
                foreach (var reg in registros)
                {
                    EscribirRegistroMedico(writer, reg);
                }
            }
        }

        public List<RegistroMedico> CargarRegistrosHospital(string idHospital)
        {
            string ruta = Path.Combine(CARPETA_HOSPITALES, $"{idHospital}_registros.dat");
            if (!File.Exists(ruta))
                return new List<RegistroMedico>();

            try
            {
                List<RegistroMedico> registros = new List<RegistroMedico>();
                using (BinaryReader reader = new BinaryReader(File.Open(ruta, FileMode.Open)))
                {
                    int count = reader.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        registros.Add(LeerRegistroMedico(reader));
                    }
                }
                return registros;
            }
            catch (Exception)
            {
                File.Delete(ruta);
                return new List<RegistroMedico>();
            }
        }

        // ===== COLA DE PACIENTES POR HOSPITAL =====
        public void GuardarColaPacientes(string idHospital, Queue<string> cola)
        {
            string ruta = Path.Combine(CARPETA_HOSPITALES, $"{idHospital}_cola.dat");
            using (BinaryWriter writer = new BinaryWriter(File.Open(ruta, FileMode.Create)))
            {
                writer.Write(cola.Count);
                foreach (var item in cola)
                {
                    writer.Write(item ?? "");
                }
            }
        }

        public Queue<string> CargarColaPacientes(string idHospital)
        {
            string ruta = Path.Combine(CARPETA_HOSPITALES, $"{idHospital}_cola.dat");
            if (!File.Exists(ruta))
                return new Queue<string>();

            try
            {
                Queue<string> cola = new Queue<string>();
                using (BinaryReader reader = new BinaryReader(File.Open(ruta, FileMode.Open)))
                {
                    int count = reader.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        cola.Enqueue(reader.ReadString());
                    }
                }
                return cola;
            }
            catch (Exception)
            {
                File.Delete(ruta);
                return new Queue<string>();
            }
        }

        // ===== ÁRBOL DE DIAGNÓSTICO =====
        public void GuardarArbol(DecisionNode raiz)
        {
            string ruta = Path.Combine(CARPETA_DATOS, "arbol_diagnostico.dat");
            using (BinaryWriter writer = new BinaryWriter(File.Open(ruta, FileMode.Create)))
            {
                EscribirNodo(writer, raiz);
            }
        }

        public DecisionNode CargarArbol()
        {
            string ruta = Path.Combine(CARPETA_DATOS, "arbol_diagnostico.dat");
            if (!File.Exists(ruta))
                return null;

            try
            {
                using (BinaryReader reader = new BinaryReader(File.Open(ruta, FileMode.Open)))
                {
                    return LeerNodo(reader);
                }
            }
            catch (Exception)
            {
                File.Delete(ruta);
                return null;
            }
        }

        // ===== MÉTODOS AUXILIARES =====
        private void EscribirRegistroMedico(BinaryWriter writer, RegistroMedico reg)
        {
            writer.Write(reg.IdRegistro ?? "");
            writer.Write(reg.IdPaciente ?? "");
            writer.Write(reg.IdHospital ?? "");
            writer.Write(reg.Fecha.ToBinary());

            writer.Write(reg.Sintomas.Count);
            foreach (var s in reg.Sintomas)
            {
                writer.Write(s ?? "");
            }

            writer.Write(reg.Diagnostico ?? "");
            writer.Write(reg.Tratamiento ?? "");
            writer.Write(reg.Confirmado);
            writer.Write(reg.IdMedico ?? "");
            writer.Write(reg.ObservacionDoctor ?? "");
        }

        private RegistroMedico LeerRegistroMedico(BinaryReader reader)
        {
            RegistroMedico reg = new RegistroMedico();
            reg.IdRegistro = reader.ReadString();
            reg.IdPaciente = reader.ReadString();
            reg.IdHospital = reader.ReadString();
            reg.Fecha = DateTime.FromBinary(reader.ReadInt64());

            int sintCount = reader.ReadInt32();
            for (int i = 0; i < sintCount; i++)
            {
                reg.Sintomas.Add(reader.ReadString());
            }

            reg.Diagnostico = reader.ReadString();
            reg.Tratamiento = reader.ReadString();
            reg.Confirmado = reader.ReadBoolean();
            reg.IdMedico = reader.ReadString();
            reg.ObservacionDoctor = reader.ReadString();

            return reg;
        }

        private void EscribirNodo(BinaryWriter writer, DecisionNode nodo)
        {
            if (nodo == null)
            {
                writer.Write(false);
                return;
            }

            writer.Write(true);
            writer.Write(nodo.Id ?? "");
            writer.Write(nodo.Pregunta ?? "");
            writer.Write(nodo.Diagnostico ?? "");
            writer.Write(nodo.RespuestaEsperada ?? "");

            writer.Write(nodo.Hijos.Count);
            foreach (var hijo in nodo.Hijos)
            {
                EscribirNodo(writer, hijo);
            }
        }

        private DecisionNode LeerNodo(BinaryReader reader)
        {
            bool existe = reader.ReadBoolean();
            if (!existe)
                return null;

            string id = reader.ReadString();
            string pregunta = reader.ReadString();
            string diagnostico = reader.ReadString();
            string respuesta = reader.ReadString();

            DecisionNode nodo;
            if (!string.IsNullOrEmpty(diagnostico))
            {
                nodo = new DecisionNode(id, diagnostico, true);
            }
            else
            {
                nodo = new DecisionNode(id, pregunta);
            }

            nodo.RespuestaEsperada = respuesta;

            int hijosCount = reader.ReadInt32();
            for (int i = 0; i < hijosCount; i++)
            {
                DecisionNode hijo = LeerNodo(reader);
                if (hijo != null)
                {
                    nodo.AgregarHijo(hijo);
                }
            }

            return nodo;
        }
    }

    // ============================================================================
    // SISTEMA PRINCIPAL
    // ============================================================================
    public class Sistema
    {
        public List<Paciente> Pacientes { get; set; }
        public List<PersonalHospitalario> Personal { get; set; }
        public List<Hospital> Hospitales { get; set; }
        public DecisionNode ArbolDiagnostico { get; set; }
        public Dictionary<string, Queue<string>> ColasPorHospital { get; set; }
        public Dictionary<string, List<RegistroMedico>> RegistrosPorHospital { get; set; }

        private GestorArchivos gestor;
        private int contadorPacientes;
        private int contadorPersonal;
        private int contadorRegistros;

        public Sistema()
        {
            gestor = new GestorArchivos();
            ColasPorHospital = new Dictionary<string, Queue<string>>();
            RegistrosPorHospital = new Dictionary<string, List<RegistroMedico>>();

            CargarDatos();

            if (Hospitales.Count == 0)
                InicializarHospitales();
            if (ArbolDiagnostico == null)
                InicializarArbolDiagnostico();
        }

        private void CargarDatos()
        {
            Pacientes = gestor.CargarPacientes();
            Personal = gestor.CargarPersonal();
            Hospitales = gestor.CargarHospitales();
            ArbolDiagnostico = gestor.CargarArbol();

            contadorPacientes = Pacientes.Count + 1;
            contadorPersonal = Personal.Count + 1;
            contadorRegistros = 1;

            foreach (var hospital in Hospitales)
            {
                ColasPorHospital[hospital.Id] = gestor.CargarColaPacientes(hospital.Id);
                RegistrosPorHospital[hospital.Id] = gestor.CargarRegistrosHospital(hospital.Id);

                foreach (var reg in RegistrosPorHospital[hospital.Id])
                {
                    if (int.TryParse(reg.IdRegistro.Substring(1), out int num))
                    {
                        if (num >= contadorRegistros)
                            contadorRegistros = num + 1;
                    }
                }
            }
        }

        public void GuardarTodosDatos()
        {
            gestor.GuardarPacientes(Pacientes);
            gestor.GuardarPersonal(Personal);
            gestor.GuardarHospitales(Hospitales);
            gestor.GuardarArbol(ArbolDiagnostico);

            foreach (var kvp in ColasPorHospital)
            {
                gestor.GuardarColaPacientes(kvp.Key, kvp.Value);
            }

            foreach (var kvp in RegistrosPorHospital)
            {
                gestor.GuardarRegistrosHospital(kvp.Key, kvp.Value);
            }
        }

        private void InicializarHospitales()
        {
            Hospitales = new List<Hospital>
            {
                new Hospital
                {
                    Id = "H001",
                    Nombre = "Hospital Nacional de Nicaragua",
                    EsPublico = true,
                    CostoConsulta = 0,
                    PrecisionDiagnostico = 85,
                    TiempoPromedioMin = 45
                },
                new Hospital
                {
                    Id = "H002",
                    Nombre = "Hospital Metropolitano Managua",
                    EsPublico = true,
                    CostoConsulta = 0,
                    PrecisionDiagnostico = 82,
                    TiempoPromedioMin = 50
                },
                new Hospital
                {
                    Id = "H003",
                    Nombre = "Clínica Premium Medical Center",
                    EsPublico = false,
                    CostoConsulta = 150.00m,
                    PrecisionDiagnostico = 95,
                    TiempoPromedioMin = 25
                },
                new Hospital
                {
                    Id = "H004",
                    Nombre = "Centro Médico VIP Salud",
                    EsPublico = false,
                    CostoConsulta = 200.00m,
                    PrecisionDiagnostico = 97,
                    TiempoPromedioMin = 20
                }
            };

            foreach (var hospital in Hospitales)
            {
                ColasPorHospital[hospital.Id] = new Queue<string>();
                RegistrosPorHospital[hospital.Id] = new List<RegistroMedico>();
            }

            // ===== CREAR ADMINISTRADOR POR DEFECTO =====
            InicializarAdministradorPorDefecto();
        }

        private void InicializarAdministradorPorDefecto()
        {
            // Verificar si ya existe el administrador
            if (Personal.Exists(p => p.Id == "ADMIN001"))
                return;

            PersonalHospitalario adminDefault = new PersonalHospitalario
            {
                Id = "ADMIN001",
                Nombre = "Administrador General",
                Email = "admin@medicenter.com",
                Password = "admin123",
                IdHospital = "H001",
                NivelAcceso = NivelAcceso.Administrador,
                CambioPassword = true // Ya no necesita cambiar password
            };

            Personal.Add(adminDefault);
            Hospitales[0].PersonalIds.Add("ADMIN001");

            Console.WriteLine("\n  ✓ Administrador por defecto creado:");
            Console.WriteLine("     ID: ADMIN001");
            Console.WriteLine("     Password: admin123");
            Console.WriteLine();
        }

        private void InicializarArbolDiagnostico()
        {
            ArbolDiagnostico = new DecisionNode("root", "¿Tiene fiebre?");

            DecisionNode nodoFiebreSi = new DecisionNode("fiebre_si", "¿Tiene tos persistente?");
            nodoFiebreSi.RespuestaEsperada = "si";

            DecisionNode nodoTosSi = new DecisionNode("tos_si", "¿Tiene dificultad para respirar?");
            nodoTosSi.RespuestaEsperada = "si";

            DecisionNode diag1 = new DecisionNode("diag1", "🚨 CRÍTICO - Posible Neumonía o COVID-19. CONSULTE MÉDICO INMEDIATAMENTE", true);
            diag1.RespuestaEsperada = "si";

            DecisionNode diag2 = new DecisionNode("diag2", "⚠️ Posible Gripe o Resfriado Fuerte. Reposo y monitoreo", true);
            diag2.RespuestaEsperada = "no";

            nodoTosSi.AgregarHijo(diag1);
            nodoTosSi.AgregarHijo(diag2);

            DecisionNode nodoTosNo = new DecisionNode("tos_no", "¿Tiene dolor de cabeza intenso?");
            nodoTosNo.RespuestaEsperada = "no";

            DecisionNode diag3 = new DecisionNode("diag3", "⚠️ Posible Migraña o Infección. Consulte médico", true);
            diag3.RespuestaEsperada = "si";

            DecisionNode diag4 = new DecisionNode("diag4", "ℹ️ Fiebre leve. Reposo y medicamento básico", true);
            diag4.RespuestaEsperada = "no";

            nodoTosNo.AgregarHijo(diag3);
            nodoTosNo.AgregarHijo(diag4);

            nodoFiebreSi.AgregarHijo(nodoTosSi);
            nodoFiebreSi.AgregarHijo(nodoTosNo);

            DecisionNode nodoFiebreNo = new DecisionNode("fiebre_no", "¿Tiene náuseas o dolor abdominal?");
            nodoFiebreNo.RespuestaEsperada = "no";

            DecisionNode diag5 = new DecisionNode("diag5", "⚠️ Posible problema gastrointestinal. Dieta ligera", true);
            diag5.RespuestaEsperada = "si";

            DecisionNode diag6 = new DecisionNode("diag6", "ℹ️ Síntomas leves. Monitoreo general", true);
            diag6.RespuestaEsperada = "no";

            nodoFiebreNo.AgregarHijo(diag5);
            nodoFiebreNo.AgregarHijo(diag6);

            ArbolDiagnostico.AgregarHijo(nodoFiebreSi);
            ArbolDiagnostico.AgregarHijo(nodoFiebreNo);
        }

        public Paciente BuscarPaciente(string id, string password)
        {
            return Pacientes.Find(p => p.Id == id && p.Password == password);
        }

        public PersonalHospitalario BuscarPersonal(string id, string password)
        {
            return Personal.Find(p => p.Id == id && p.Password == password);
        }

        public Hospital BuscarHospital(string id)
        {
            return Hospitales.Find(h => h.Id == id);
        }

        public List<Hospital> ObtenerHospitalesDisponibles(TipoSeguro seguro)
        {
            List<Hospital> disponibles = new List<Hospital>();

            switch (seguro)
            {
                case TipoSeguro.SeguroCompleto:
                    return new List<Hospital>(Hospitales);

                case TipoSeguro.SeguroBasico:
                case TipoSeguro.SinSeguro:
                    disponibles = Hospitales.FindAll(h => h.EsPublico);
                    break;
            }

            return disponibles;
        }

        public List<Hospital> ObtenerHospitalesPrivados()
        {
            return Hospitales.FindAll(h => !h.EsPublico);
        }

        public string GenerarIdPaciente()
        {
            return $"P{contadorPacientes++:D4}";
        }

        public string GenerarIdPersonal()
        {
            return $"M{contadorPersonal++:D4}";
        }

        public string GenerarIdRegistro()
        {
            return $"R{contadorRegistros++:D5}";
        }
    }

    // ============================================================================
    // CLASE MENU
    // ============================================================================
    public class Menu
    {
        private Sistema sistema;

        public Menu()
        {
            sistema = new Sistema();
        }

        public void MostrarMenuPrincipal()
        {
            bool salir = false;

            do
            {
                Console.Clear();
                Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
                Console.WriteLine("║                                                    ║");
                Console.WriteLine("║            🏥 MEDICENTER v2.0 🏥                  ║");
                Console.WriteLine("║        Sistema de Gestión Médica Integral         ║");
                Console.WriteLine("║                                                    ║");
                Console.WriteLine("╚════════════════════════════════════════════════════╝");
                Console.WriteLine("\n  ┌──────────────────────────────────────────────┐");
                Console.WriteLine("  │  Seleccione el tipo de usuario:             │");
                Console.WriteLine("  ├──────────────────────────────────────────────┤");
                Console.WriteLine("  │  1. 👤 Paciente                              │");
                Console.WriteLine("  │  2. 👨‍⚕️ Personal Hospitalario                │");
                Console.WriteLine("  │  0. 🚪 Salir                                 │");
                Console.WriteLine("  └──────────────────────────────────────────────┘");
                Console.Write("\n  ➤ Opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        MenuPacienteInicial();
                        break;
                    case "2":
                        MenuPersonalInicial();
                        break;
                    case "0":
                        Console.WriteLine("\n  💾 Guardando datos...");
                        sistema.GuardarTodosDatos();
                        Console.WriteLine("  ✓ Datos guardados exitosamente");
                        Console.WriteLine("\n  ╔════════════════════════════════════════════╗");
                        Console.WriteLine("  ║  Gracias por usar MEDICENTER              ║");
                        Console.WriteLine("  ║  ¡Cuídese y hasta pronto! 👋              ║");
                        Console.WriteLine("  ╚════════════════════════════════════════════╝");
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("\n  ❌ Opción no válida");
                        Console.ReadKey();
                        break;
                }

            } while (!salir);
        }

        // ===== MENÚ PACIENTE =====
        private void MenuPacienteInicial()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ÁREA DE PACIENTES                     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n  1. 🔐 Iniciar Sesión");
            Console.WriteLine("  2. 📝 Registrarse");
            Console.WriteLine("  0. ⬅️  Volver");
            Console.Write("\n  ➤ Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    IniciarSesionPaciente();
                    break;
                case "2":
                    RegistrarPaciente();
                    break;
            }
        }

        private void IniciarSesionPaciente()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║           INICIO DE SESIÓN - PACIENTE              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Console.Write("\n  📧 ID de usuario: ");
            string id = Console.ReadLine();

            Console.Write("  🔑 Contraseña: ");
            string password = LeerPassword();

            Paciente paciente = sistema.BuscarPaciente(id, password);

            if (paciente != null)
            {
                Console.WriteLine("\n  ✓ Acceso concedido");
                Console.WriteLine($"  Bienvenido/a, {paciente.Nombre}");
                Console.ReadKey();
                MenuPaciente(paciente);
            }
            else
            {
                Console.WriteLine("\n  ❌ Credenciales incorrectas");
                Console.ReadKey();
            }
        }

        private void RegistrarPaciente()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║           REGISTRO DE NUEVO PACIENTE               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Paciente nuevoPaciente = new Paciente();
            nuevoPaciente.Id = sistema.GenerarIdPaciente();

            Console.Write("\n  👤 Nombre completo: ");
            nuevoPaciente.Nombre = Console.ReadLine();

            Console.Write("  📧 Email: ");
            nuevoPaciente.Email = Console.ReadLine();

            Console.Write("  🔑 Contraseña: ");
            nuevoPaciente.Password = LeerPassword();

            Console.Write("\n  🎂 Edad: ");
            if (!int.TryParse(Console.ReadLine(), out int edad))
            {
                Console.WriteLine("\n  ❌ Edad inválida");
                Console.ReadKey();
                return;
            }
            nuevoPaciente.Edad = edad;

            Console.Write("  📱 Teléfono: ");
            nuevoPaciente.Telefono = Console.ReadLine();

            // Género
            Console.WriteLine("\n  👥 Género:");
            Console.WriteLine("     1. Masculino");
            Console.WriteLine("     2. Femenino");
            Console.WriteLine("     3. Otro");
            Console.Write("  ➤ Opción: ");
            switch (Console.ReadLine())
            {
                case "1": nuevoPaciente.Genero = Genero.Masculino; break;
                case "2": nuevoPaciente.Genero = Genero.Femenino; break;
                case "3": nuevoPaciente.Genero = Genero.Otro; break;
                default: nuevoPaciente.Genero = Genero.Otro; break;
            }

            // Tipo de sangre
            Console.WriteLine("\n  🩸 Tipo de Sangre:");
            Console.WriteLine("     1. A+    2. A-    3. B+    4. B-");
            Console.WriteLine("     5. O+    6. O-    7. AB+   8. AB-");
            Console.Write("  ➤ Opción: ");
            switch (Console.ReadLine())
            {
                case "1": nuevoPaciente.TipoSangre = TipoSangre.A_Positivo; break;
                case "2": nuevoPaciente.TipoSangre = TipoSangre.A_Negativo; break;
                case "3": nuevoPaciente.TipoSangre = TipoSangre.B_Positivo; break;
                case "4": nuevoPaciente.TipoSangre = TipoSangre.B_Negativo; break;
                case "5": nuevoPaciente.TipoSangre = TipoSangre.O_Positivo; break;
                case "6": nuevoPaciente.TipoSangre = TipoSangre.O_Negativo; break;
                case "7": nuevoPaciente.TipoSangre = TipoSangre.AB_Positivo; break;
                case "8": nuevoPaciente.TipoSangre = TipoSangre.AB_Negativo; break;
                default: nuevoPaciente.TipoSangre = TipoSangre.O_Positivo; break;
            }

            // Seguro médico
            Console.WriteLine("\n  🏥 Seguro Médico:");
            Console.WriteLine("     1. Sin seguro (Acceso solo a hospitales públicos)");
            Console.WriteLine("     2. Seguro básico (Acceso a hospitales públicos)");
            Console.WriteLine("     3. Seguro completo (Acceso a todos los hospitales)");
            Console.Write("  ➤ Opción: ");
            switch (Console.ReadLine())
            {
                case "1": nuevoPaciente.TipoSeguro = TipoSeguro.SinSeguro; break;
                case "2": nuevoPaciente.TipoSeguro = TipoSeguro.SeguroBasico; break;
                case "3": nuevoPaciente.TipoSeguro = TipoSeguro.SeguroCompleto; break;
                default: nuevoPaciente.TipoSeguro = TipoSeguro.SinSeguro; break;
            }

            if (nuevoPaciente.TipoSeguro != TipoSeguro.SinSeguro)
            {
                Console.Write("  📋 Número de seguro médico: ");
                nuevoPaciente.NumeroSeguro = Console.ReadLine();
            }

            Console.Write("\n  🚨 Contacto de emergencia (nombre y teléfono): ");
            nuevoPaciente.ContactoEmergencia = Console.ReadLine();

            sistema.Pacientes.Add(nuevoPaciente);
            sistema.GuardarTodosDatos();

            Console.WriteLine("\n  ✓ Registro exitoso!");
            Console.WriteLine($"  Su ID es: {nuevoPaciente.Id}");
            Console.WriteLine("  Guarde su ID y contraseña para iniciar sesión");
            Console.ReadKey();
        }

        private void MenuPaciente(Paciente paciente)
        {
            bool salir = false;

            do
            {
                Console.Clear();
                Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
                Console.WriteLine($"║  Paciente: {paciente.Nombre,-37} ║");
                Console.WriteLine("╚════════════════════════════════════════════════════╝");
                Console.WriteLine("\n  1. 🏥 Seleccionar Hospital y Solicitar Consulta");
                Console.WriteLine("  2. 📋 Ver mi Historial Médico");
                Console.WriteLine("  3. 📊 Comparar Hospitales");
                Console.WriteLine("  4. 👤 Ver mi Información Personal");
                Console.WriteLine("  5. ✏️  Actualizar mis Datos");
                Console.WriteLine("  0. 🚪 Cerrar Sesión");
                Console.Write("\n  ➤ Opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        SeleccionarHospitalYConsultar(paciente);
                        break;
                    case "2":
                        MostrarHistorialPaciente(paciente);
                        break;
                    case "3":
                        CompararHospitales(paciente);
                        break;
                    case "4":
                        paciente.MostrarInformacion();
                        Console.ReadKey();
                        break;
                    case "5":
                        ActualizarDatosPaciente(paciente);
                        break;
                    case "0":
                        sistema.GuardarTodosDatos();
                        Console.WriteLine("\n  💾 Sesión guardada. Hasta pronto!");
                        Console.ReadKey();
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("\n  ❌ Opción no válida");
                        Console.ReadKey();
                        break;
                }

            } while (!salir);
        }

        private void SeleccionarHospitalYConsultar(Paciente paciente)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║          SELECCIONAR HOSPITAL                      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            List<Hospital> disponibles = sistema.ObtenerHospitalesDisponibles(paciente.TipoSeguro);
            List<Hospital> privados = sistema.ObtenerHospitalesPrivados();

            if (disponibles.Count > 0)
            {
                Console.WriteLine("\n  ✅ Hospitales Disponibles (Según su seguro):");
                Console.WriteLine("  ════════════════════════════════════════════════");
                for (int i = 0; i < disponibles.Count; i++)
                {
                    Console.WriteLine($"\n  {i + 1}.");
                    disponibles[i].MostrarInformacion();
                }
            }

            if (paciente.TipoSeguro != TipoSeguro.SeguroCompleto)
            {
                Console.WriteLine("\n  ─────────────────────────────────────────────────");
                Console.WriteLine("  💰 OTROS HOSPITALES (Requieren pago de consulta):");
                Console.WriteLine("  ─────────────────────────────────────────────────");

                int offset = disponibles.Count;
                for (int i = 0; i < privados.Count; i++)
                {
                    Console.WriteLine($"\n  {offset + i + 1}.");
                    privados[i].MostrarInformacion();
                }
            }

            Console.Write("\n  ➤ Seleccione el hospital (0 para cancelar): ");
            if (!int.TryParse(Console.ReadLine(), out int seleccion) || seleccion == 0)
            {
                return;
            }

            Hospital hospitalSeleccionado = null;
            bool requierePago = false;

            if (seleccion > 0 && seleccion <= disponibles.Count)
            {
                hospitalSeleccionado = disponibles[seleccion - 1];
            }
            else if (seleccion > disponibles.Count && seleccion <= disponibles.Count + privados.Count)
            {
                hospitalSeleccionado = privados[seleccion - disponibles.Count - 1];
                requierePago = true;
            }

            if (hospitalSeleccionado == null)
            {
                Console.WriteLine("\n  ❌ Selección inválida");
                Console.ReadKey();
                return;
            }

            if (requierePago)
            {
                Console.WriteLine($"\n  💰 Este hospital requiere pago de consulta: ${hospitalSeleccionado.CostoConsulta:F2}");
                Console.Write("  ¿Desea continuar? (s/n): ");
                if (Console.ReadLine().ToLower() != "s")
                {
                    return;
                }
            }

            IngresarSintomasYDiagnostico(paciente, hospitalSeleccionado);
        }

        private void IngresarSintomasYDiagnostico(Paciente paciente, Hospital hospital)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║            INGRESAR SÍNTOMAS                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine($"\n  Hospital: {hospital.Nombre}");

            RegistroMedico nuevoRegistro = new RegistroMedico();
            nuevoRegistro.IdRegistro = sistema.GenerarIdRegistro();
            nuevoRegistro.IdPaciente = paciente.Id;
            nuevoRegistro.IdHospital = hospital.Id;

            string[] sintomasFrecuentes = {
                "Fiebre", "Tos", "Dolor de cabeza", "Dolor de garganta",
                "Fatiga", "Náuseas", "Dolor abdominal", "Dificultad para respirar",
                "Mareos", "Dolor muscular"
            };

            Console.WriteLine("\n  Síntomas frecuentes:");
            for (int i = 0; i < sintomasFrecuentes.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {sintomasFrecuentes[i]}");
            }

            Console.WriteLine("\n  Ingrese los números de síntomas separados por coma (ej: 1,3,5)");
            Console.Write("  ➤ Síntomas: ");
            string entrada = Console.ReadLine();

            string[] numeros = entrada.Split(',');
            foreach (string num in numeros)
            {
                if (int.TryParse(num.Trim(), out int indice) && indice >= 1 && indice <= sintomasFrecuentes.Length)
                {
                    nuevoRegistro.Sintomas.Add(sintomasFrecuentes[indice - 1]);
                }
            }

            if (nuevoRegistro.Sintomas.Count == 0)
            {
                Console.WriteLine("\n  ❌ No se ingresaron síntomas válidos");
                Console.ReadKey();
                return;
            }

            // Realizar diagnóstico automático
            Console.WriteLine("\n  🔍 Analizando síntomas...");
            System.Threading.Thread.Sleep(1000);

            string diagnostico = RealizarDiagnosticoInteractivo();
            nuevoRegistro.Diagnostico = diagnostico;
            nuevoRegistro.Tratamiento = "Pendiente de revisión médica";

            // Agregar a registros del hospital
            if (!sistema.RegistrosPorHospital.ContainsKey(hospital.Id))
            {
                sistema.RegistrosPorHospital[hospital.Id] = new List<RegistroMedico>();
            }
            sistema.RegistrosPorHospital[hospital.Id].Add(nuevoRegistro);

            // Agregar al historial del paciente
            paciente.Historial.Add(nuevoRegistro);

            // Agregar a cola del hospital
            if (!sistema.ColasPorHospital.ContainsKey(hospital.Id))
            {
                sistema.ColasPorHospital[hospital.Id] = new Queue<string>();
            }
            string clave = $"{paciente.Id}|{nuevoRegistro.IdRegistro}";
            sistema.ColasPorHospital[hospital.Id].Enqueue(clave);

            sistema.GuardarTodosDatos();

            Console.WriteLine("\n  ════════════════════════════════════════════════════");
            Console.WriteLine("  ✓ Consulta registrada exitosamente");
            Console.WriteLine($"  📋 ID de Registro: {nuevoRegistro.IdRegistro}");
            Console.WriteLine($"  🏥 Hospital: {hospital.Nombre}");
            Console.WriteLine($"  📊 Diagnóstico Preliminar: {diagnostico}");
            Console.WriteLine($"  👨‍⚕️ Un médico revisará su caso pronto");
            Console.WriteLine($"  📍 Posición en cola: {sistema.ColasPorHospital[hospital.Id].Count}");
            Console.WriteLine("  ════════════════════════════════════════════════════");
            Console.ReadKey();
        }

        private string RealizarDiagnosticoInteractivo()
        {
            Console.WriteLine("\n  Responda las siguientes preguntas con 'si' o 'no':\n");

            DecisionNode nodoActual = sistema.ArbolDiagnostico;

            while (!nodoActual.EsHoja())
            {
                Console.Write($"  ❓ {nodoActual.Pregunta} (si/no): ");
                string respuesta = Console.ReadLine().ToLower().Trim();

                bool encontrado = false;
                foreach (DecisionNode hijo in nodoActual.Hijos)
                {
                    if (hijo.RespuestaEsperada == respuesta)
                    {
                        nodoActual = hijo;
                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("  ⚠️ Respuesta inválida. Use 'si' o 'no'");
                }
            }

            return nodoActual.Diagnostico;
        }

        private void MostrarHistorialPaciente(Paciente paciente)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║            HISTORIAL MÉDICO                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            if (paciente.Historial.Count == 0)
            {
                Console.WriteLine("\n  ℹ️  No tiene registros médicos");
                Console.ReadKey();
                return;
            }

            foreach (var registro in paciente.Historial)
            {
                registro.MostrarRegistro();
            }

            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private void CompararHospitales(Paciente paciente)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║          COMPARACIÓN DE HOSPITALES                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Console.WriteLine("\n  ┌─────┬──────────────────────────┬──────────┬────────┬─────────┐");
            Console.WriteLine("  │ ID  │ Hospital                 │ Tipo     │ Precis.│ Tiempo  │");
            Console.WriteLine("  ├─────┼──────────────────────────┼──────────┼────────┼─────────┤");

            foreach (var hospital in sistema.Hospitales)
            {
                string tipo = hospital.EsPublico ? "Público" : "Privado";
                Console.WriteLine($"  │ {hospital.Id} │ {hospital.Nombre,-24} │ {tipo,-8} │ {hospital.PrecisionDiagnostico,4}%  │ {hospital.TiempoPromedioMin,4} min│");
            }

            Console.WriteLine("  └─────┴──────────────────────────┴──────────┴────────┴─────────┘");
            Console.ReadKey();
        }

        private void ActualizarDatosPaciente(Paciente paciente)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║          ACTUALIZAR DATOS PERSONALES               ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n  1. Actualizar teléfono");
            Console.WriteLine("  2. Actualizar email");
            Console.WriteLine("  3. Actualizar contacto de emergencia");
            Console.WriteLine("  4. Cambiar contraseña");
            Console.WriteLine("  0. Volver");
            Console.Write("\n  ➤ Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("\n  Nuevo teléfono: ");
                    paciente.Telefono = Console.ReadLine();
                    Console.WriteLine("  ✓ Teléfono actualizado");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;
                case "2":
                    Console.Write("\n  Nuevo email: ");
                    paciente.Email = Console.ReadLine();
                    Console.WriteLine("  ✓ Email actualizado");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;
                case "3":
                    Console.Write("\n  Nuevo contacto de emergencia: ");
                    paciente.ContactoEmergencia = Console.ReadLine();
                    Console.WriteLine("  ✓ Contacto actualizado");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;
                case "4":
                    Console.Write("\n  Nueva contraseña: ");
                    paciente.Password = LeerPassword();
                    Console.WriteLine("\n  ✓ Contraseña actualizada");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;
            }
        }

        // ===== MENÚ PERSONAL HOSPITALARIO =====
        private void MenuPersonalInicial()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║          ÁREA DE PERSONAL HOSPITALARIO             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n  1. 🔐 Iniciar Sesión");
            Console.WriteLine("  2. 👨‍💼 Registro de Personal (Solo Administradores)");
            Console.WriteLine("  0. ⬅️  Volver");
            Console.Write("\n  ➤ Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    IniciarSesionPersonal();
                    break;
                case "2":
                    RegistrarPersonalPorAdmin();
                    break;
            }
        }

        private void IniciarSesionPersonal()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║       INICIO DE SESIÓN - PERSONAL HOSPITALARIO     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Console.Write("\n  📧 ID de usuario: ");
            string id = Console.ReadLine();

            Console.Write("  🔑 Contraseña: ");
            string password = LeerPassword();

            PersonalHospitalario personal = sistema.BuscarPersonal(id, password);

            if (personal != null)
            {
                Console.WriteLine("\n  ✓ Acceso concedido");
                Console.WriteLine($"  Bienvenido/a, {personal.Nombre}");
                Console.ReadKey();

                // Verificar si necesita cambiar contraseña
                if (!personal.CambioPassword && password == "medicenter2025")
                {
                    Console.Clear();
                    Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
                    Console.WriteLine("║          CAMBIO DE CONTRASEÑA REQUERIDO            ║");
                    Console.WriteLine("╚════════════════════════════════════════════════════╝");
                    Console.WriteLine("\n  ⚠️  Por seguridad, debe cambiar su contraseña");
                    Console.Write("\n  Nueva contraseña: ");
                    string nuevaPass = LeerPassword();
                    Console.Write("  Confirmar contraseña: ");
                    string confirmar = LeerPassword();

                    if (nuevaPass == confirmar)
                    {
                        personal.Password = nuevaPass;
                        personal.CambioPassword = true;
                        sistema.GuardarTodosDatos();
                        Console.WriteLine("\n  ✓ Contraseña actualizada exitosamente");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("\n  ❌ Las contraseñas no coinciden");
                        Console.ReadKey();
                        return;
                    }
                }

                if (personal.NivelAcceso == NivelAcceso.Administrador)
                {
                    MenuAdministrador(personal);
                }
                else
                {
                    MenuMedicoGeneral(personal);
                }
            }
            else
            {
                Console.WriteLine("\n  ❌ Credenciales incorrectas");
                Console.ReadKey();
            }
        }

        private void RegistrarPersonalPorAdmin()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║      REGISTRO DE PERSONAL (ADMINISTRADOR)          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Console.Write("\n  📧 ID de Administrador: ");
            string idAdmin = Console.ReadLine();

            Console.Write("  🔑 Contraseña: ");
            string passAdmin = LeerPassword();

            PersonalHospitalario admin = sistema.BuscarPersonal(idAdmin, passAdmin);

            if (admin == null || admin.NivelAcceso != NivelAcceso.Administrador)
            {
                Console.WriteLine("\n  ❌ Acceso denegado. Solo administradores pueden registrar personal");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n  ✓ Acceso administrativo verificado");
            Console.WriteLine("\n  ─────────────────────────────────────────────────");
            Console.WriteLine("  Registro de Nuevo Personal:");
            Console.WriteLine("  ─────────────────────────────────────────────────");

            PersonalHospitalario nuevoPersonal = new PersonalHospitalario();
            nuevoPersonal.Id = sistema.GenerarIdPersonal();
            nuevoPersonal.Password = "medicenter2025"; // Contraseña por defecto

            Console.Write("\n  👤 Nombre completo: ");
            nuevoPersonal.Nombre = Console.ReadLine();

            Console.Write("  📧 Email: ");
            nuevoPersonal.Email = Console.ReadLine();

            // Seleccionar hospital
            Console.WriteLine("\n  🏥 Hospitales disponibles:");
            for (int i = 0; i < sistema.Hospitales.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {sistema.Hospitales[i].Nombre} ({sistema.Hospitales[i].Id})");
            }
            Console.Write("\n  ➤ Seleccione hospital: ");
            if (int.TryParse(Console.ReadLine(), out int selHosp) && selHosp > 0 && selHosp <= sistema.Hospitales.Count)
            {
                nuevoPersonal.IdHospital = sistema.Hospitales[selHosp - 1].Id;
            }
            else
            {
                Console.WriteLine("\n  ❌ Hospital inválido");
                Console.ReadKey();
                return;
            }

            // Nivel de acceso
            Console.WriteLine("\n  👨‍⚕️ Nivel de Acceso:");
            Console.WriteLine("  1. Médico General");
            Console.WriteLine("  2. Administrador");
            Console.Write("\n  ➤ Opción: ");
            switch (Console.ReadLine())
            {
                case "1":
                    nuevoPersonal.NivelAcceso = NivelAcceso.MedicoGeneral;
                    Console.Write("\n  🩺 Especialidad: ");
                    nuevoPersonal.Especialidad = Console.ReadLine();
                    break;
                case "2":
                    nuevoPersonal.NivelAcceso = NivelAcceso.Administrador;
                    break;
                default:
                    nuevoPersonal.NivelAcceso = NivelAcceso.MedicoGeneral;
                    Console.Write("\n  🩺 Especialidad: ");
                    nuevoPersonal.Especialidad = Console.ReadLine();
                    break;
            }

            sistema.Personal.Add(nuevoPersonal);

            // Agregar al hospital
            Hospital hospital = sistema.BuscarHospital(nuevoPersonal.IdHospital);
            if (hospital != null)
            {
                hospital.PersonalIds.Add(nuevoPersonal.Id);
            }

            sistema.GuardarTodosDatos();

            Console.WriteLine("\n  ════════════════════════════════════════════════════");
            Console.WriteLine("  ✓ Personal registrado exitosamente");
            Console.WriteLine($"  📋 ID: {nuevoPersonal.Id}");
            Console.WriteLine($"  🔑 Contraseña por defecto: medicenter2025");
            Console.WriteLine("  ⚠️  El usuario deberá cambiarla al iniciar sesión");
            Console.WriteLine("  ════════════════════════════════════════════════════");
            Console.ReadKey();
        }

        // ===== MENÚ ADMINISTRADOR =====
        private void MenuAdministrador(PersonalHospitalario admin)
        {
            bool salir = false;

            do
            {
                Console.Clear();
                Hospital hospital = sistema.BuscarHospital(admin.IdHospital);
                Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
                Console.WriteLine($"║  👨‍💼 ADMINISTRADOR - {admin.Nombre,-28} ║");
                Console.WriteLine($"║  🏥 {hospital?.Nombre,-45} ║");
                Console.WriteLine("╚════════════════════════════════════════════════════╝");
                Console.WriteLine("\n  1. 👥 Gestionar Personal del Hospital");
                Console.WriteLine("  2. 📊 Ver Estadísticas del Hospital");
                Console.WriteLine("  3. 📋 Ver Registros Médicos");
                Console.WriteLine("  4. 🏥 Ver Cola de Pacientes");
                Console.WriteLine("  5. 👤 Ver mi Información");
                Console.WriteLine("  6. 🔑 Cambiar Contraseña");
                Console.WriteLine("  0. 🚪 Cerrar Sesión");
                Console.Write("\n  ➤ Opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        GestionarPersonalHospital(admin);
                        break;
                    case "2":
                        VerEstadisticasHospital(admin.IdHospital);
                        break;
                    case "3":
                        VerRegistrosMedicosHospital(admin.IdHospital);
                        break;
                    case "4":
                        VerColaPacientesHospital(admin.IdHospital);
                        break;
                    case "5":
                        admin.MostrarInformacion();
                        Console.ReadKey();
                        break;
                    case "6":
                        CambiarPasswordPersonal(admin);
                        break;
                    case "0":
                        sistema.GuardarTodosDatos();
                        Console.WriteLine("\n  💾 Sesión guardada. Hasta pronto!");
                        Console.ReadKey();
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("\n  ❌ Opción no válida");
                        Console.ReadKey();
                        break;
                }

            } while (!salir);
        }

        // ===== MENÚ MÉDICO GENERAL =====
        private void MenuMedicoGeneral(PersonalHospitalario medico)
        {
            bool salir = false;

            do
            {
                Console.Clear();
                Hospital hospital = sistema.BuscarHospital(medico.IdHospital);
                Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
                Console.WriteLine($"║  👨‍⚕️ MÉDICO - {medico.Nombre,-35} ║");
                Console.WriteLine($"║  🏥 {hospital?.Nombre,-45} ║");
                Console.WriteLine("╚════════════════════════════════════════════════════╝");
                Console.WriteLine("\n  1. 🩺 Atender Paciente (Cola)");
                Console.WriteLine("  2. ✅ Validar Diagnósticos");
                Console.WriteLine("  3. 📋 Ver Registros del Hospital");
                Console.WriteLine("  4. 👥 Mis Pacientes Asignados");
                Console.WriteLine("  5. 👤 Ver mi Información");
                Console.WriteLine("  6. 🔑 Cambiar Contraseña");
                Console.WriteLine("  0. 🚪 Cerrar Sesión");
                Console.Write("\n  ➤ Opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AtenderPaciente(medico);
                        break;
                    case "2":
                        ValidarDiagnosticosMedico(medico);
                        break;
                    case "3":
                        VerRegistrosMedicosHospital(medico.IdHospital);
                        break;
                    case "4":
                        VerMisPacientes(medico);
                        break;
                    case "5":
                        medico.MostrarInformacion();
                        Console.ReadKey();
                        break;
                    case "6":
                        CambiarPasswordPersonal(medico);
                        break;
                    case "0":
                        sistema.GuardarTodosDatos();
                        Console.WriteLine("\n  💾 Sesión guardada. Hasta pronto!");
                        Console.ReadKey();
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("\n  ❌ Opción no válida");
                        Console.ReadKey();
                        break;
                }

            } while (!salir);
        }

        // ===== FUNCIONES DE ADMINISTRADOR =====
        private void GestionarPersonalHospital(PersonalHospitalario admin)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║        GESTIÓN DE PERSONAL DEL HOSPITAL            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Hospital hospital = sistema.BuscarHospital(admin.IdHospital);
            if (hospital == null)
            {
                Console.WriteLine("\n  ❌ Error al cargar hospital");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n  Hospital: {hospital.Nombre}");
            Console.WriteLine("  ────────────────────────────────────────────────────");

            var personalHospital = sistema.Personal.FindAll(p => p.IdHospital == admin.IdHospital);

            if (personalHospital.Count == 0)
            {
                Console.WriteLine("\n  ℹ️  No hay personal registrado en este hospital");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n  Personal del Hospital:");
            for (int i = 0; i < personalHospital.Count; i++)
            {
                var p = personalHospital[i];
                Console.WriteLine($"\n  {i + 1}. [{p.Id}] {p.Nombre}");
                Console.WriteLine($"     Nivel: {p.NivelAcceso}");
                if (!string.IsNullOrEmpty(p.Especialidad))
                    Console.WriteLine($"     Especialidad: {p.Especialidad}");
                Console.WriteLine($"     Pacientes asignados: {p.PacientesAsignados.Count}");
            }

            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private void VerEstadisticasHospital(string idHospital)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║        ESTADÍSTICAS DEL HOSPITAL                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Hospital hospital = sistema.BuscarHospital(idHospital);
            if (hospital == null) return;

            var registros = sistema.RegistrosPorHospital.ContainsKey(idHospital)
                ? sistema.RegistrosPorHospital[idHospital]
                : new List<RegistroMedico>();

            var cola = sistema.ColasPorHospital.ContainsKey(idHospital)
                ? sistema.ColasPorHospital[idHospital]
                : new Queue<string>();

            int confirmados = registros.FindAll(r => r.Confirmado).Count;
            int pendientes = registros.Count - confirmados;

            Console.WriteLine($"\n  Hospital: {hospital.Nombre}");
            Console.WriteLine("  ════════════════════════════════════════════════════");
            Console.WriteLine($"  📊 Total de Registros: {registros.Count}");
            Console.WriteLine($"  ✅ Diagnósticos Confirmados: {confirmados}");
            Console.WriteLine($"  ⧗ Diagnósticos Pendientes: {pendientes}");
            Console.WriteLine($"  👥 Pacientes en Cola: {cola.Count}");
            Console.WriteLine($"  👨‍⚕️ Personal del Hospital: {hospital.PersonalIds.Count}");
            Console.WriteLine($"  🎯 Precisión de Diagnóstico: {hospital.PrecisionDiagnostico}%");
            Console.WriteLine($"  ⏱️ Tiempo Promedio: {hospital.TiempoPromedioMin} min");
            Console.WriteLine("  ════════════════════════════════════════════════════");

            Console.ReadKey();
        }

        private void VerRegistrosMedicosHospital(string idHospital)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║        REGISTROS MÉDICOS DEL HOSPITAL              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            if (!sistema.RegistrosPorHospital.ContainsKey(idHospital))
            {
                Console.WriteLine("\n  ℹ️  No hay registros en este hospital");
                Console.ReadKey();
                return;
            }

            var registros = sistema.RegistrosPorHospital[idHospital];

            if (registros.Count == 0)
            {
                Console.WriteLine("\n  ℹ️  No hay registros en este hospital");
                Console.ReadKey();
                return;
            }

            foreach (var registro in registros)
            {
                registro.MostrarRegistro();
            }

            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private void VerColaPacientesHospital(string idHospital)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║           COLA DE PACIENTES                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            if (!sistema.ColasPorHospital.ContainsKey(idHospital) ||
                sistema.ColasPorHospital[idHospital].Count == 0)
            {
                Console.WriteLine("\n  ℹ️  No hay pacientes en cola");
                Console.ReadKey();
                return;
            }

            var cola = sistema.ColasPorHospital[idHospital];
            string[] colaArray = cola.ToArray();

            Console.WriteLine($"\n  Total de pacientes en espera: {colaArray.Length}");
            Console.WriteLine("  ────────────────────────────────────────────────────");

            for (int i = 0; i < colaArray.Length; i++)
            {
                string[] partes = colaArray[i].Split('|');
                string idPaciente = partes[0];
                string idRegistro = partes[1];

                Paciente paciente = sistema.Pacientes.Find(p => p.Id == idPaciente);

                Console.WriteLine($"\n  {i + 1}. Paciente: {paciente?.Nombre ?? idPaciente}");
                Console.WriteLine($"     ID: {idPaciente} | Registro: {idRegistro}");
            }

            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ===== FUNCIONES DE MÉDICO =====
        private void AtenderPaciente(PersonalHospitalario medico)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║           ATENDER PACIENTE                         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            if (!sistema.ColasPorHospital.ContainsKey(medico.IdHospital) ||
                sistema.ColasPorHospital[medico.IdHospital].Count == 0)
            {
                Console.WriteLine("\n  ℹ️  No hay pacientes en cola");
                Console.ReadKey();
                return;
            }

            string clave = sistema.ColasPorHospital[medico.IdHospital].Dequeue();
            string[] partes = clave.Split('|');
            string idPaciente = partes[0];
            string idRegistro = partes[1];

            Paciente paciente = sistema.Pacientes.Find(p => p.Id == idPaciente);
            RegistroMedico registro = sistema.RegistrosPorHospital[medico.IdHospital]
                .Find(r => r.IdRegistro == idRegistro);

            if (paciente == null || registro == null)
            {
                Console.WriteLine("\n  ❌ Error al cargar datos del paciente");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n  Paciente: {paciente.Nombre}");
            Console.WriteLine($"  ID: {paciente.Id} | Edad: {paciente.Edad}");
            registro.MostrarRegistro();

            Console.WriteLine("\n  ──────────────────────────────────────────────────");
            Console.WriteLine("  1. ✅ Confirmar diagnóstico");
            Console.WriteLine("  2. ✏️  Modificar diagnóstico");
            Console.WriteLine("  3. 💊 Agregar tratamiento");
            Console.WriteLine("  4. 📝 Agregar observaciones");
            Console.WriteLine("  5. ⬅️  Devolver a cola");
            Console.Write("\n  ➤ Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    registro.Confirmado = true;
                    registro.IdMedico = medico.Id;
                    if (!medico.PacientesAsignados.Contains(paciente.Id))
                        medico.PacientesAsignados.Add(paciente.Id);
                    Console.WriteLine("\n  ✓ Diagnóstico confirmado");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;

                case "2":
                    Console.Write("\n  Nuevo diagnóstico: ");
                    registro.Diagnostico = Console.ReadLine();
                    registro.Confirmado = true;
                    registro.IdMedico = medico.Id;
                    if (!medico.PacientesAsignados.Contains(paciente.Id))
                        medico.PacientesAsignados.Add(paciente.Id);
                    Console.WriteLine("  ✓ Diagnóstico actualizado");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;

                case "3":
                    Console.Write("\n  Tratamiento recomendado: ");
                    registro.Tratamiento = Console.ReadLine();
                    Console.WriteLine("  ✓ Tratamiento agregado");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;

                case "4":
                    Console.Write("\n  Observaciones médicas: ");
                    registro.ObservacionDoctor = Console.ReadLine();
                    Console.WriteLine("  ✓ Observaciones agregadas");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;

                case "5":
                    sistema.ColasPorHospital[medico.IdHospital].Enqueue(clave);
                    Console.WriteLine("\n  ↩️  Paciente devuelto a la cola");
                    sistema.GuardarTodosDatos();
                    Console.ReadKey();
                    break;

                default:
                    Console.WriteLine("\n  ❌ Opción no válida");
                    Console.ReadKey();
                    break;
            }
        }

        private void ValidarDiagnosticosMedico(PersonalHospitalario medico)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║         VALIDAR DIAGNÓSTICOS PENDIENTES            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            if (!sistema.RegistrosPorHospital.ContainsKey(medico.IdHospital))
            {
                Console.WriteLine("\n  ℹ️  No hay registros");
                Console.ReadKey();
                return;
            }

            var pendientes = sistema.RegistrosPorHospital[medico.IdHospital]
                .FindAll(r => !r.Confirmado);

            if (pendientes.Count == 0)
            {
                Console.WriteLine("\n  ✓ Todos los diagnósticos están confirmados");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n  Diagnósticos pendientes: {pendientes.Count}");

            foreach (var registro in pendientes)
            {
                registro.MostrarRegistro();
            }

            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private void VerMisPacientes(PersonalHospitalario medico)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║         MIS PACIENTES ASIGNADOS                    ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            if (medico.PacientesAsignados.Count == 0)
            {
                Console.WriteLine("\n  ℹ️  No tiene pacientes asignados");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n  Total de pacientes: {medico.PacientesAsignados.Count}");
            Console.WriteLine("  ────────────────────────────────────────────────────");

            foreach (string idPaciente in medico.PacientesAsignados)
            {
                Paciente paciente = sistema.Pacientes.Find(p => p.Id == idPaciente);
                if (paciente != null)
                {
                    Console.WriteLine($"\n  [{paciente.Id}] {paciente.Nombre}");
                    Console.WriteLine($"  Edad: {paciente.Edad} | Registros: {paciente.Historial.Count}");
                }
            }

            Console.WriteLine("\n  Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        private void CambiarPasswordPersonal(PersonalHospitalario personal)
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║           CAMBIAR CONTRASEÑA                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");

            Console.Write("\n  Contraseña actual: ");
            string actual = LeerPassword();

            if (actual != personal.Password)
            {
                Console.WriteLine("\n  ❌ Contraseña incorrecta");
                Console.ReadKey();
                return;
            }

            Console.Write("  Nueva contraseña: ");
            string nueva = LeerPassword();

            Console.Write("  Confirmar contraseña: ");
            string confirmar = LeerPassword();

            if (nueva != confirmar)
            {
                Console.WriteLine("\n  ❌ Las contraseñas no coinciden");
                Console.ReadKey();
                return;
            }

            personal.Password = nueva;
            personal.CambioPassword = true;
            sistema.GuardarTodosDatos();

            Console.WriteLine("\n  ✓ Contraseña actualizada exitosamente");
            Console.ReadKey();
        }

        private string LeerPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
    }
}