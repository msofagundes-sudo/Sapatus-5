using Microsoft.AspNetCore.Identity;
using Sapatus.Models;

namespace Sapatus.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager)
        {
            context.Database.EnsureCreated();

            // Criar roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Criar admin
            var adminEmail = "admin@sapatus";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    PrimeiroNome = "Administrador",
                    UltimoNome = "Sapatus",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "@AdminSafe123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    
                    // Criar carteira para o admin
                    var wallet = new Wallet
                    {
                        UserId = adminUser.Id,
                        Saldo = 1000,
                        DataCriacao = DateTime.Now
                    };
                    context.Wallets.Add(wallet);
                    await context.SaveChangesAsync();
                }
            }

            // Adicionar produtos de exemplo se não existirem
            if (!context.Produtos.Any())
            {
                await SeedProdutos(context);
            }
        }

        private static async Task SeedProdutos(ApplicationDbContext context)
        {
            var produtos = new List<Produto>
            {
                new Produto
                {
                    Nome = "Nike Air Max 90",
                    Descricao = "Ténis icónico da Nike com tecnologia Air Max para máximo conforto. Design atemporal que nunca sai de moda.",
                    Preco = 129.99m,
                    Categoria = CategoriaProduto.Casual,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "39", Cor = "Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "40", Cor = "Branco", Quantidade = 20 },
                        new StockItem { Tamanho = "41", Cor = "Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "38", Cor = "Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "39", Cor = "Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "40", Cor = "Vermelho", Quantidade = 5 },
                        new StockItem { Tamanho = "41", Cor = "Vermelho", Quantidade = 7 },
                        new StockItem { Tamanho = "42", Cor = "Vermelho", Quantidade = 6 }
                    }
                },
                new Produto
                {
                    Nome = "Adidas Ultraboost 22",
                    Descricao = "Ténis de running de alta performance com tecnologia Boost para energia infinita. Conforto superior para longas distâncias.",
                    Preco = 179.99m,
                    Categoria = CategoriaProduto.Running,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1587563871167-1ee9c731aefb?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Preto", Quantidade = 20 },
                        new StockItem { Tamanho = "40", Cor = "Preto", Quantidade = 25 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 22 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "39", Cor = "Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "40", Cor = "Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "41", Cor = "Branco", Quantidade = 20 },
                        new StockItem { Tamanho = "42", Cor = "Branco", Quantidade = 16 },
                        new StockItem { Tamanho = "43", Cor = "Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Azul", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Azul", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Azul", Quantidade = 8 }
                    }
                },
                new Produto
                {
                    Nome = "Puma RS-X3",
                    Descricao = "Ténis lifestyle com design arrojado e tecnologia Running System. Estilo urbano e conforto incomparável.",
                    Preco = 109.99m,
                    Categoria = CategoriaProduto.Lifestyle,
                    Marca = "Puma",
                    ImagemUrl = "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Cinza", Quantidade = 12 },
                        new StockItem { Tamanho = "39", Cor = "Cinza", Quantidade = 15 },
                        new StockItem { Tamanho = "40", Cor = "Cinza", Quantidade = 18 },
                        new StockItem { Tamanho = "41", Cor = "Cinza", Quantidade = 14 },
                        new StockItem { Tamanho = "42", Cor = "Cinza", Quantidade = 10 },
                        new StockItem { Tamanho = "39", Cor = "Branco/Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "40", Cor = "Branco/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Preto", Quantidade = 9 }
                    }
                },
                new Produto
                {
                    Nome = "New Balance 574",
                    Descricao = "Clássico da New Balance com versatilidade para o dia a dia. Conforto duradouro e estilo atemporal.",
                    Preco = 89.99m,
                    Categoria = CategoriaProduto.Casual,
                    Marca = "New Balance",
                    ImagemUrl = "https://images.unsplash.com/photo-1551107696-a4b0c5a0d9a2?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "37", Cor = "Cinza", Quantidade = 15 },
                        new StockItem { Tamanho = "38", Cor = "Cinza", Quantidade = 20 },
                        new StockItem { Tamanho = "39", Cor = "Cinza", Quantidade = 22 },
                        new StockItem { Tamanho = "40", Cor = "Cinza", Quantidade = 25 },
                        new StockItem { Tamanho = "41", Cor = "Cinza", Quantidade = 20 },
                        new StockItem { Tamanho = "42", Cor = "Cinza", Quantidade = 18 },
                        new StockItem { Tamanho = "38", Cor = "Azul Marinho", Quantidade = 10 },
                        new StockItem { Tamanho = "39", Cor = "Azul Marinho", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Azul Marinho", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Azul Marinho", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Azul Marinho", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Nike Air Force 1",
                    Descricao = "O lendário ténis de basquetebol que se tornou um ícone da cultura urbana. Design clássico e durabilidade excecional.",
                    Preco = 99.99m,
                    Categoria = CategoriaProduto.Basquetebol,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1595950653106-6c9ebd614d3a?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Branco", Quantidade = 30 },
                        new StockItem { Tamanho = "39", Cor = "Branco", Quantidade = 35 },
                        new StockItem { Tamanho = "40", Cor = "Branco", Quantidade = 40 },
                        new StockItem { Tamanho = "41", Cor = "Branco", Quantidade = 38 },
                        new StockItem { Tamanho = "42", Cor = "Branco", Quantidade = 32 },
                        new StockItem { Tamanho = "43", Cor = "Branco", Quantidade = 25 },
                        new StockItem { Tamanho = "40", Cor = "Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "43", Cor = "Preto", Quantidade = 12 }
                    }
                },
                new Produto
                {
                    Nome = "Asics Gel-Kayano 28",
                    Descricao = "Ténis de running premium com tecnologia GEL para amortecimento superior. Estabilidade e conforto para corredores exigentes.",
                    Preco = 159.99m,
                    Categoria = CategoriaProduto.Running,
                    Marca = "Asics",
                    ImagemUrl = "https://images.unsplash.com/photo-1562183241-b937e95585b6?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Azul/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Azul/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Branco", Quantidade = 14 },
                        new StockItem { Tamanho = "43", Cor = "Azul/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "40", Cor = "Preto/Dourado", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Dourado", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Dourado", Quantidade = 8 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Dourado", Quantidade = 6 }
                    }
                },
                new Produto
                {
                    Nome = "Vans Old Skool",
                    Descricao = "O clássico skate shoe da Vans com o icónico sidestripe. Estilo atemporal e durabilidade comprovada.",
                    Preco = 74.99m,
                    Categoria = CategoriaProduto.Casual,
                    Marca = "Vans",
                    ImagemUrl = "https://images.unsplash.com/photo-1525966222134-fcfa99b8ae77?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "36", Cor = "Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "37", Cor = "Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "38", Cor = "Preto", Quantidade = 22 },
                        new StockItem { Tamanho = "39", Cor = "Preto", Quantidade = 25 },
                        new StockItem { Tamanho = "40", Cor = "Preto", Quantidade = 28 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 24 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 20 },
                        new StockItem { Tamanho = "38", Cor = "Xadrez", Quantidade = 10 },
                        new StockItem { Tamanho = "39", Cor = "Xadrez", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Xadrez", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Xadrez", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Xadrez", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Jordan 1 Mid",
                    Descricao = "O icónico ténis de basquetebol que revolucionou o desporto e a moda. Um must-have para qualquer coleção.",
                    Preco = 129.99m,
                    Categoria = CategoriaProduto.Basquetebol,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1552346154-21d32810aba3?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Vermelho/Preto/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "39", Cor = "Vermelho/Preto/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "40", Cor = "Vermelho/Preto/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Vermelho/Preto/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Vermelho/Preto/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "40", Cor = "Azul/Branco", Quantidade = 6 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Branco", Quantidade = 6 },
                        new StockItem { Tamanho = "43", Cor = "Azul/Branco", Quantidade = 5 }
                    }
                },
                // FUTEBOL
                new Produto
                {
                    Nome = "Nike Mercurial Superfly 9",
                    Descricao = "Chuteiras de futebol de alto desempenho com tecnologia Zoom Air para explosão máxima no campo.",
                    Preco = 249.99m,
                    Categoria = CategoriaProduto.Futebol,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1511886929837-354d827aae26?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Amarelo/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Amarelo/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Amarelo/Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Amarelo/Preto", Quantidade = 14 },
                        new StockItem { Tamanho = "43", Cor = "Amarelo/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "40", Cor = "Rosa/Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Rosa/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Rosa/Preto", Quantidade = 8 }
                    }
                },
                new Produto
                {
                    Nome = "Adidas Predator Edge",
                    Descricao = "Chuteiras de futebol com tecnologia Zone Skin para controlo de bola superior. Domina o jogo.",
                    Preco = 219.99m,
                    Categoria = CategoriaProduto.Futebol,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1579298245158-33e8f568f7d3?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Vermelho", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Vermelho", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Vermelho", Quantidade = 20 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Vermelho", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Azul", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Azul", Quantidade = 12 }
                    }
                },
                new Produto
                {
                    Nome = "Puma Future Z 1.4",
                    Descricao = "Chuteiras de futebol com ajuste adaptativo FUZIONFIT+ para máximo conforto e agilidade.",
                    Preco = 189.99m,
                    Categoria = CategoriaProduto.Futebol,
                    Marca = "Puma",
                    ImagemUrl = "https://images.unsplash.com/photo-1611510338559-2f463335092c?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Laranja/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "40", Cor = "Laranja/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Laranja/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Laranja/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "43", Cor = "Laranja/Preto", Quantidade = 8 }
                    }
                },
                new Produto
                {
                    Nome = "Mizuno Morelia Neo III",
                    Descricao = "Chuteiras de futebol em pele de canguru para toque de bola excecional e conforto premium.",
                    Preco = 199.99m,
                    Categoria = CategoriaProduto.Futebol,
                    Marca = "Mizuno",
                    ImagemUrl = "https://images.unsplash.com/photo-1566577739112-5180d4bf9390?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Branco/Azul", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Azul", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Azul", Quantidade = 12 },
                        new StockItem { Tamanho = "43", Cor = "Branco/Azul", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Dourado", Quantidade = 6 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Dourado", Quantidade = 8 }
                    }
                },
                // TENIS
                new Produto
                {
                    Nome = "Nike Court Air Zoom Vapor",
                    Descricao = "Ténis de ténis profissional com tecnologia Zoom Air para resposta rápida e estabilidade lateral.",
                    Preco = 149.99m,
                    Categoria = CategoriaProduto.Tenis,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1595433707802-6b2626ef1c91?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Branco/Verde", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Verde", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Verde", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Branco/Verde", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Adidas Barricade",
                    Descricao = "Ténis de ténis icónicos com durabilidade excecional e suporte para movimentos intensos.",
                    Preco = 139.99m,
                    Categoria = CategoriaProduto.Tenis,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1584735175315-9d5df23860e6?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 20 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Branco", Quantidade = 12 }
                    }
                },
                new Produto
                {
                    Nome = "Asics Gel-Resolution 9",
                    Descricao = "Ténis de ténis com tecnologia GEL para amortecimento e estabilidade em cortes rápidos.",
                    Preco = 159.99m,
                    Categoria = CategoriaProduto.Tenis,
                    Marca = "Asics",
                    ImagemUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Branco/Azul", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Azul", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Azul", Quantidade = 15 },
                        new StockItem { Tamanho = "43", Cor = "Branco/Azul", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Laranja", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Laranja", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Wilson Rush Pro 4.0",
                    Descricao = "Ténis de ténis leves e responsivos para jogadores de todos os níveis.",
                    Preco = 119.99m,
                    Categoria = CategoriaProduto.Tenis,
                    Marca = "Wilson",
                    ImagemUrl = "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Branco/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Branco/Preto", Quantidade = 10 }
                    }
                },
                // TREINO
                new Produto
                {
                    Nome = "Nike Metcon 8",
                    Descricao = "Ténis de treino versáteis para CrossFit e treino funcional. Estabilidade e durabilidade excecionais.",
                    Preco = 129.99m,
                    Categoria = CategoriaProduto.Treino,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1605348532760-6753d2c43329?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 22 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 20 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "40", Cor = "Cinza/Vermelho", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Cinza/Vermelho", Quantidade = 12 }
                    }
                },
                new Produto
                {
                    Nome = "Reebok Nano X3",
                    Descricao = "Ténis de treino premium para CrossFit com estabilidade para levantamentos e flexibilidade para cardio.",
                    Preco = 139.99m,
                    Categoria = CategoriaProduto.Treino,
                    Marca = "Reebok",
                    ImagemUrl = "https://images.unsplash.com/photo-1582588678413-dbf45f4823e9?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 22 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 25 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Branco", Quantidade = 15 }
                    }
                },
                new Produto
                {
                    Nome = "Under Armour TriBase Reign 5",
                    Descricao = "Ténis de treino com excelente tração e estabilidade para treinos intensos de força.",
                    Preco = 119.99m,
                    Categoria = CategoriaProduto.Treino,
                    Marca = "Under Armour",
                    ImagemUrl = "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Cinza", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Cinza", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Cinza", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Cinza", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Preto", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Nobull Trainer+",
                    Descricao = "Ténis de treino minimalista e durável para todo o tipo de treinos funcionais.",
                    Preco = 149.99m,
                    Categoria = CategoriaProduto.Treino,
                    Marca = "Nobull",
                    ImagemUrl = "https://images.unsplash.com/photo-1551107696-a4b0c5a0d9a2?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "43", Cor = "Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Branco", Quantidade = 10 }
                    }
                },
                // RUNNING - Mais produtos
                new Produto
                {
                    Nome = "Nike Pegasus 40",
                    Descricao = "Ténis de running versáteis para todos os tipos de corredores. Conforto e resposta excecionais.",
                    Preco = 119.99m,
                    Categoria = CategoriaProduto.Running,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Cinza/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "40", Cor = "Cinza/Branco", Quantidade = 20 },
                        new StockItem { Tamanho = "41", Cor = "Cinza/Branco", Quantidade = 25 },
                        new StockItem { Tamanho = "42", Cor = "Cinza/Branco", Quantidade = 22 },
                        new StockItem { Tamanho = "43", Cor = "Cinza/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 15 }
                    }
                },
                new Produto
                {
                    Nome = "Brooks Ghost 15",
                    Descricao = "Ténis de running neutros com amortecimento suave para treinos diários confortáveis.",
                    Preco = 139.99m,
                    Categoria = CategoriaProduto.Running,
                    Marca = "Brooks",
                    ImagemUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Azul/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Azul/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Cinza/Verde", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Cinza/Verde", Quantidade = 10 }
                    }
                },
                // CASUAL - Mais produtos
                new Produto
                {
                    Nome = "Converse Chuck Taylor All Star",
                    Descricao = "O clássico atemporal que nunca sai de moda. Versátil e confortável para o dia a dia.",
                    Preco = 69.99m,
                    Categoria = CategoriaProduto.Casual,
                    Marca = "Converse",
                    ImagemUrl = "https://images.unsplash.com/photo-1607522370275-f14206abe5d3?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "36", Cor = "Preto", Quantidade = 20 },
                        new StockItem { Tamanho = "37", Cor = "Preto", Quantidade = 25 },
                        new StockItem { Tamanho = "38", Cor = "Preto", Quantidade = 30 },
                        new StockItem { Tamanho = "39", Cor = "Preto", Quantidade = 35 },
                        new StockItem { Tamanho = "40", Cor = "Preto", Quantidade = 40 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 35 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 30 },
                        new StockItem { Tamanho = "38", Cor = "Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "39", Cor = "Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "40", Cor = "Branco", Quantidade = 20 }
                    }
                },
                new Produto
                {
                    Nome = "Adidas Stan Smith",
                    Descricao = "O icónico ténis branco com detalhes verdes. Um clássico da moda urbana.",
                    Preco = 89.99m,
                    Categoria = CategoriaProduto.Casual,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1560769629-975e13f0c470?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Branco/Verde", Quantidade = 18 },
                        new StockItem { Tamanho = "39", Cor = "Branco/Verde", Quantidade = 22 },
                        new StockItem { Tamanho = "40", Cor = "Branco/Verde", Quantidade = 28 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Verde", Quantidade = 25 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Verde", Quantidade = 20 },
                        new StockItem { Tamanho = "40", Cor = "Branco/Azul", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Azul", Quantidade = 15 }
                    }
                },
                // BASQUETEBOL - Mais produtos
                new Produto
                {
                    Nome = "LeBron 20",
                    Descricao = "Ténis de basquetebol de alto desempenho inspirados no rei LeBron James. Potência e agilidade.",
                    Preco = 199.99m,
                    Categoria = CategoriaProduto.Basquetebol,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1605348532760-6753d2c43329?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Dourado", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Dourado", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Dourado", Quantidade = 15 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Dourado", Quantidade = 10 },
                        new StockItem { Tamanho = "44", Cor = "Preto/Dourado", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Roxo/Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "43", Cor = "Roxo/Preto", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Curry Flow 10",
                    Descricao = "Ténis de basquetebol leves e responsivos do MVP Stephen Curry. Precisão em cada movimento.",
                    Preco = 159.99m,
                    Categoria = CategoriaProduto.Basquetebol,
                    Marca = "Under Armour",
                    ImagemUrl = "https://images.unsplash.com/photo-1511556532299-8f662fc26c06?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Azul/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "43", Cor = "Azul/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Dourado", Quantidade = 6 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Dourado", Quantidade = 8 }
                    }
                },
                // LIFESTYLE - Mais produtos
                new Produto
                {
                    Nome = "Yeezy Boost 350 V2",
                    Descricao = "Ténis lifestyle de edição limitada com tecnologia Boost para conforto excecional.",
                    Preco = 229.99m,
                    Categoria = CategoriaProduto.Lifestyle,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1584735175315-9d5df23860e6?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Bege", Quantidade = 8 },
                        new StockItem { Tamanho = "40", Cor = "Bege", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Bege", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Bege", Quantidade = 10 },
                        new StockItem { Tamanho = "43", Cor = "Bege", Quantidade = 6 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 6 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 8 }
                    }
                },
                new Produto
                {
                    Nome = "Balenciaga Triple S",
                    Descricao = "Ténis chunky de luxo que definiu uma era na moda urbana. Statement piece único.",
                    Preco = 795.99m,
                    Categoria = CategoriaProduto.Lifestyle,
                    Marca = "Balenciaga",
                    ImagemUrl = "https://images.unsplash.com/photo-1552346154-21d32810aba3?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Branco", Quantidade = 5 },
                        new StockItem { Tamanho = "40", Cor = "Branco", Quantidade = 6 },
                        new StockItem { Tamanho = "41", Cor = "Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Branco", Quantidade = 6 },
                        new StockItem { Tamanho = "43", Cor = "Branco", Quantidade = 4 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 4 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 5 }
                    }
                },
                new Produto
                {
                    Nome = "New Balance 550",
                    Descricao = "Ténis retro de basquetebol reinventado para o lifestyle moderno. Estilo vintage autêntico.",
                    Preco = 119.99m,
                    Categoria = CategoriaProduto.Lifestyle,
                    Marca = "New Balance",
                    ImagemUrl = "https://images.unsplash.com/photo-1595950653106-6c9ebd614d3a?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Branco/Verde", Quantidade = 10 },
                        new StockItem { Tamanho = "39", Cor = "Branco/Verde", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Branco/Verde", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Verde", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Verde", Quantidade = 10 },
                        new StockItem { Tamanho = "40", Cor = "Branco/Vermelho", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Vermelho", Quantidade = 10 }
                    }
                },
                // === NOVOS PRODUTOS FUTEBOL ===
                new Produto
                {
                    Nome = "Nike Phantom GT2 Elite",
                    Descricao = "Chuteiras de futebol com textura Generative Texture para controlo de bola preciso em qualquer condição.",
                    Preco = 269.99m,
                    Categoria = CategoriaProduto.Futebol,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1511886929837-354d827aae26?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Volt/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Volt/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Volt/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "43", Cor = "Volt/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Rosa/Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Rosa/Preto", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Adidas Copa Sense",
                    Descricao = "Chuteiras de futebol em pele de canguru com tecnologia Sensepods para ajuste perfeito ao calcanhar.",
                    Preco = 229.99m,
                    Categoria = CategoriaProduto.Futebol,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1579298245158-33e8f568f7d3?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Branco/Preto/Dourado", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Preto/Dourado", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Preto/Dourado", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Branco/Preto/Dourado", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Vermelho", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Vermelho", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "New Balance Furon v7",
                    Descricao = "Chuteiras de futebol ultraleves para jogadores explosivos. Velocidade máxima em cada sprint.",
                    Preco = 179.99m,
                    Categoria = CategoriaProduto.Futebol,
                    Marca = "New Balance",
                    ImagemUrl = "https://images.unsplash.com/photo-1611510338559-2f463335092c?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "39", Cor = "Azul/Laranja", Quantidade = 10 },
                        new StockItem { Tamanho = "40", Cor = "Azul/Laranja", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Laranja", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Laranja", Quantidade = 12 },
                        new StockItem { Tamanho = "43", Cor = "Azul/Laranja", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 10 }
                    }
                },
                // === NOVOS PRODUTOS TENIS ===
                new Produto
                {
                    Nome = "Nike Zoom Vapor Cage 4",
                    Descricao = "Ténis de ténis com durabilidade reforçada para jogadores agressivos. Suporte máximo em deslizamentos.",
                    Preco = 169.99m,
                    Categoria = CategoriaProduto.Tenis,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1595433707802-6b2626ef1c91?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Branco/Preto/Vermelho", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Preto/Vermelho", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Preto/Vermelho", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Branco/Preto/Vermelho", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Branco", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Head Revolt Pro 4.0",
                    Descricao = "Ténis de ténis com tecnologia TRI-NRG para o equilíbrio perfeito entre potência e conforto.",
                    Preco = 149.99m,
                    Categoria = CategoriaProduto.Tenis,
                    Marca = "Head",
                    ImagemUrl = "https://images.unsplash.com/photo-1584735175315-9d5df23860e6?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Branco", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Laranja", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Laranja", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Babolat Propulse Fury",
                    Descricao = "Ténis de ténis com suporte excecional e estabilidade para jogadores de competição.",
                    Preco = 139.99m,
                    Categoria = CategoriaProduto.Tenis,
                    Marca = "Babolat",
                    ImagemUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Amarelo/Preto", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Amarelo/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Amarelo/Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Amarelo/Preto", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Azul", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Azul", Quantidade = 10 }
                    }
                },
                // === NOVOS PRODUTOS TREINO ===
                new Produto
                {
                    Nome = "Adidas Dropset Trainer",
                    Descricao = "Ténis de treino versáteis com amortecimento responsivo para HIIT e treino de força.",
                    Preco = 119.99m,
                    Categoria = CategoriaProduto.Treino,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1605348532760-6753d2c43329?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 22 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Cinza/Laranja", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Cinza/Laranja", Quantidade = 12 }
                    }
                },
                new Produto
                {
                    Nome = "Puma Fuse 2.0",
                    Descricao = "Ténis de treino com sola plana para estabilidade em levantamentos e agilidade em movimentos.",
                    Preco = 109.99m,
                    Categoria = CategoriaProduto.Treino,
                    Marca = "Puma",
                    ImagemUrl = "https://images.unsplash.com/photo-1582588678413-dbf45f4823e9?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 18 },
                        new StockItem { Tamanho = "43", Cor = "Preto/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Vermelho/Preto", Quantidade = 8 },
                        new StockItem { Tamanho = "42", Cor = "Vermelho/Preto", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Nike Free Metcon 5",
                    Descricao = "Ténis de treino com flexibilidade natural e estabilidade para treinos funcionais variados.",
                    Preco = 124.99m,
                    Categoria = CategoriaProduto.Treino,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "40", Cor = "Cinza/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Cinza/Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "42", Cor = "Cinza/Preto", Quantidade = 22 },
                        new StockItem { Tamanho = "43", Cor = "Cinza/Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Azul/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "42", Cor = "Azul/Branco", Quantidade = 12 }
                    }
                },
                // === NOVOS PRODUTOS LIFESTYLE ===
                new Produto
                {
                    Nome = "Adidas Forum Low",
                    Descricao = "Ténis lifestyle retro dos anos 80 com design icónico e conforto moderno.",
                    Preco = 99.99m,
                    Categoria = CategoriaProduto.Lifestyle,
                    Marca = "Adidas",
                    ImagemUrl = "https://images.unsplash.com/photo-1551107696-a4b0c5a0d9a2?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Branco/Azul", Quantidade = 12 },
                        new StockItem { Tamanho = "39", Cor = "Branco/Azul", Quantidade = 15 },
                        new StockItem { Tamanho = "40", Cor = "Branco/Azul", Quantidade = 18 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Azul", Quantidade = 15 },
                        new StockItem { Tamanho = "42", Cor = "Branco/Azul", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Branco/Vermelho", Quantidade = 10 },
                        new StockItem { Tamanho = "41", Cor = "Branco/Vermelho", Quantidade = 12 }
                    }
                },
                new Produto
                {
                    Nome = "Nike Dunk Low",
                    Descricao = "Ténis lifestyle icónico que transcendeu as quadras de basquetebol para a cultura urbana.",
                    Preco = 109.99m,
                    Categoria = CategoriaProduto.Lifestyle,
                    Marca = "Nike",
                    ImagemUrl = "https://images.unsplash.com/photo-1549298916-b41d501d3772?w=500",
                    EmDestaque = true,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "38", Cor = "Preto/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "39", Cor = "Preto/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Preto/Branco", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Preto/Branco", Quantidade = 12 },
                        new StockItem { Tamanho = "42", Cor = "Preto/Branco", Quantidade = 10 },
                        new StockItem { Tamanho = "40", Cor = "Syracuse", Quantidade = 8 },
                        new StockItem { Tamanho = "41", Cor = "Syracuse", Quantidade = 10 }
                    }
                },
                new Produto
                {
                    Nome = "Puma Suede Classic",
                    Descricao = "O clássico ténis de camurça da Puma. Estilo atemporal desde 1968.",
                    Preco = 79.99m,
                    Categoria = CategoriaProduto.Lifestyle,
                    Marca = "Puma",
                    ImagemUrl = "https://images.unsplash.com/photo-1607522370275-f14206abe5d3?w=500",
                    EmDestaque = false,
                    DataCriacao = DateTime.Now,
                    Stocks = new List<StockItem>
                    {
                        new StockItem { Tamanho = "37", Cor = "Preto", Quantidade = 15 },
                        new StockItem { Tamanho = "38", Cor = "Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "39", Cor = "Preto", Quantidade = 22 },
                        new StockItem { Tamanho = "40", Cor = "Preto", Quantidade = 25 },
                        new StockItem { Tamanho = "41", Cor = "Preto", Quantidade = 20 },
                        new StockItem { Tamanho = "42", Cor = "Preto", Quantidade = 18 },
                        new StockItem { Tamanho = "39", Cor = "Azul", Quantidade = 12 },
                        new StockItem { Tamanho = "40", Cor = "Azul", Quantidade = 15 },
                        new StockItem { Tamanho = "41", Cor = "Azul", Quantidade = 12 }
                    }
                }
            };

            foreach (var produto in produtos)
            {
                context.Produtos.Add(produto);
            }

            await context.SaveChangesAsync();
        }
    }
}
