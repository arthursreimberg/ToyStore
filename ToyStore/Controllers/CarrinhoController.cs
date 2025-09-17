using Microsoft.AspNetCore.Mvc;
using ToyStore.Repositorio;

namespace ToyStore.Controllers
{
    public class CarrinhoController : Controller
    {
        //variável de leitura para acessar o repositório e assim utilizar de seus métodos
        private readonly CarrinhoRepositorio _carrinhoRepositorio;
        private readonly ProdutoRepositorio _produtoRepositorio;

        public CarrinhoController(CarrinhoRepositorio carrinhoRepositorio, ProdutoRepositorio produtoRepositorio)
        {
            // atribuindo a instancia das duas classes de repositorio
            _carrinhoRepositorio = carrinhoRepositorio;
            _produtoRepositorio = produtoRepositorio;
        }
        public async Task<IActionResult> Index()
        {
            var cartItems = _carrinhoRepositorio.CarrinhoItems(HttpContext.Session);
            // Iterar sobre os itens do carrinho e buscar os detalhes do produto
            foreach (var item in cartItems)
            {
                // valida se o produto existe ou não através do seu id
                item.Produto = await _produtoRepositorio.ProdutosPorId(item.ProdutoId);
            }
            ViewBag.TotalCarrinho = _carrinhoRepositorio.TotalCarrinho(HttpContext.Session);
            return View(cartItems);
        }

        //Método para criação/postagem de algo. Nesse caso para adicionar itens ao carrinho
        [HttpPost]
        public async Task<IActionResult> AdicionarCarrinho(int produtoId, int quantidade = 1)
        {
            var produto = await _produtoRepositorio.ProdutosPorId(produtoId);
            //verifica se o produto do carrinho existe, se não existir aparecerá uma mensagem e o usuário retornará para a tela inicial
            if (produto == null)
            {
                TempData["Message"] = "Produto não encontrado.";
                return RedirectToAction("Index", "Home");
            }

            //se a validação for bem sucedida e o produto existir, será adicionado ao carrinho
            _carrinhoRepositorio.AdicionarCarrinho(HttpContext.Session, produto, quantidade);
            return RedirectToAction("Index", "Carrinho");
        }

        [HttpPost]
        public IActionResult AlterarQuantidadeItem(int produtoId, int novaQuantidade)
        {
            _carrinhoRepositorio.AlterarQuantidadeItem(HttpContext.Session, produtoId, novaQuantidade);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int produtoId)
        {
            _carrinhoRepositorio.RemoverItemCarrinho(HttpContext.Session, produtoId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult LimparCarrinho()
        {
            _carrinhoRepositorio.LimparCarrinho(HttpContext.Session);
            return RedirectToAction("Index");
        }

    }
}
