import { TestBed } from '@angular/core/testing';
import { Observable, of } from 'rxjs';
import { SessaoDeCompra } from './sessao-de-compra';
import { CompraRegistrada, ComprasService } from '../../services/compras.service';
import { Obra } from '../../models/obra';

describe('SessaoDeCompra', () => {
  let componente: SessaoDeCompra;
  let idsEnviados: number[][];
  let respostaCompra$: Observable<CompraRegistrada>;

  const obra: Obra = {
    id: 7,
    titulo: 'Aurora',
    imagem: '/img/aurora.jpg',
    categoria: 'Pintura',
    preco: 125.5,
  };

  const compra: CompraRegistrada = {
    id: 'pedido-1',
    criadoEm: '2026-01-01',
    obras: [obra],
    total: obra.preco,
    status: 'Aguardando pagamento',
  };

  beforeEach(() => {
    idsEnviados = [];
    respostaCompra$ = of(compra);

    TestBed.configureTestingModule({
      providers: [
        {
          provide: ComprasService,
          useValue: {
            registrar: (ids: number[]) => {
              idsEnviados.push(ids);
              return respostaCompra$;
            },
          },
        },
      ],
    });

    componente = TestBed.runInInjectionContext(() => new SessaoDeCompra());
  });

  it('calcula o total das obras', () => {
    componente.obras = [obra, { ...obra, id: 8, preco: 20 }];

    expect(componente.total).toBe(145.5);
  });

  it('não envia uma compra com o carrinho vazio', () => {
    componente.registrarCompra();

    expect(idsEnviados).toEqual([]);
  });

  it('envia os IDs das obras e emite a compra criada', () => {
    componente.obras = [obra];
    let compraEmitida: CompraRegistrada | undefined;
    componente.compraCriada.subscribe((valor) => {
      compraEmitida = valor;
    });

    componente.registrarCompra();

    expect(idsEnviados).toEqual([[7]]);
    expect(compraEmitida).toEqual(compra);
    expect(componente.registrandoCompra()).toBe(false);
  });
});
