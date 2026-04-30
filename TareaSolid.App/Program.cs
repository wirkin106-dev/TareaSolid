using TareaSolid.App.DIP;
using TareaSolid.App.ISP;
using TareaSolid.App.LSP;
using TareaSolid.App.OCP;
using TareaSolid.App.SRP;

// SRP - Demostración
Console.WriteLine("=== SRP ===");
var pedido = new Pedido();
pedido.CrearPedido("Juan", "Laptop");

var envio = new GestorEnvio();
envio.EnviarPedido("Juan", "Calle 5");

var factura = new GeneradorFactura();
factura.ImprimirFactura("Juan", "Laptop");

//fin srp

// OCP - Original
Console.WriteLine("\n=== OCP - Original ===");
var calculadora = new OCP_Original();
Console.WriteLine("Descuento Regular: " + calculadora.CalcularDescuento("Regular", 100));
Console.WriteLine("Descuento Premium: " + calculadora.CalcularDescuento("Premium", 100));

// OCP - Solución
Console.WriteLine("\n=== OCP - Solución ===");
var regular = new ClienteRegular();
Console.WriteLine("Descuento Regular: " + regular.CalcularDescuento(100));

var premium = new ClientePremium();
Console.WriteLine("Descuento Premium: " + premium.CalcularDescuento(100));

var vip = new ClienteVIP();
Console.WriteLine("Descuento VIP: " + vip.CalcularDescuento(100));

//fin de ocp 



// LSP - Original
Console.WriteLine("\n=== LSP - Original ===");
var vehiculo = new Vehiculo();
vehiculo.Conducir();

var bicicleta = new Bicicleta();
bicicleta.Conducir();

var coche = new Coche();
coche.Conducir();
coche.AbrirMaletero();

// LSP - Solución
Console.WriteLine("\n=== LSP - Solución ===");
var bicicletaRef = new BicicletaRefactorizada();
bicicletaRef.Conducir();

var cocheRef = new CocheRefactorizado();
cocheRef.Conducir();
cocheRef.AbrirMaletero();
//fin de lsp



// ISP - Original
Console.WriteLine("\n=== ISP - Original ===");
var programador = new Programador();
programador.Trabajar();
programador.Descansar();
programador.Comer();

var gerente = new Gerente();
gerente.Trabajar();
gerente.Descansar();
gerente.Comer();

// ISP - Solución
Console.WriteLine("\n=== ISP - Solución ===");
var programadorRef = new ProgramadorRefactorizado();
programadorRef.Trabajar();
programadorRef.Descansar();
programadorRef.Comer();

var gerenteRef = new GerenteRefactorizado();
gerenteRef.Trabajar();
gerenteRef.Descansar();
gerenteRef.Comer();
//fin del isp

// DIP - Original
Console.WriteLine("\n=== DIP - Original ===");
var envioOriginal = new EnvioDeCorreo();
envioOriginal.EnviarCorreo("juan@mail.com", "Hola Juan");

// DIP - Solución
Console.WriteLine("\n=== DIP - Solución ===");
var envioSmtp = new EnvioDeCorreoRefactorizado(new SmtpClienteRefactorizado());
envioSmtp.EnviarCorreo("juan@mail.com", "Hola via SMTP");

var envioApi = new EnvioDeCorreoRefactorizado(new ApiCorreoExterno());
envioApi.EnviarCorreo("juan@mail.com", "Hola via API");
