import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { InicioPage } from './inicio-page';
import { Obra } from '../../models/obra';

describe('InicioPage', () => {
  let pagina: InicioPage;

  const obra: Obra = {
    id: 1,
    titulo: 'Aurora',
    imagem: '/img/aurora.jpg',
    categoria: 'Pintura',
    preco: 50,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter([])],
    });

    pagina = TestBed.runInInjectionContext(() => new InicioPage());
  });

  it('adiciona uma obra ao carrinho', () => {
    pagina.adicionarAoCarrinho(obra);

    expect(pagina.obrasNoCarrinho).toEqual([obra]);
  });

  it('não adiciona a mesma obra duas vezes', () => {
    pagina.adicionarAoCarrinho(obra);
    pagina.adicionarAoCarrinho({ ...obra, titulo: 'Cópia' });

    expect(pagina.obrasNoCarrinho).toEqual([obra]);
  });

  it('remove uma obra sem remover as outras', () => {
    const outraObra = { ...obra, id: 2, titulo: 'Outra obra' };
    pagina.adicionarAoCarrinho(obra);
    pagina.adicionarAoCarrinho(outraObra);

    pagina.removerDoCarrinho(obra);

    expect(pagina.obrasNoCarrinho).toEqual([outraObra]);
  });
});
