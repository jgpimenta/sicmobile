import { Component, OnDestroy, OnInit, computed, input, output, signal } from '@angular/core';
import { ambienteLocal } from '../../core/ambiente-local';
import { FotoCapturada } from '../../core/api/modelos';

interface Localizacao {
  latitude: number;
  longitude: number;
}

/** Praça da Sé, em São Paulo. Só é oferecida no ambiente local. */
const LOCALIZACAO_TESTE: Localizacao = { latitude: -23.55052, longitude: -46.633308 };

/**
 * Tira a foto pela câmera, sem acesso à galeria, e guarda junto a localização daquele momento.
 * Sem localização não há foto, porque a marca d'água precisa das coordenadas.
 */
@Component({
  selector: 'app-captura-foto',
  templateUrl: './captura-foto.component.html',
  styleUrl: './tarefas.css'
})
export class CapturaFotoComponent implements OnInit, OnDestroy {
  readonly enviando = input(false);
  readonly confirmada = output<FotoCapturada>();
  readonly cancelada = output<void>();

  readonly modoTeste = ambienteLocal();
  readonly camera = signal<MediaStream | null>(null);
  readonly erroCamera = signal<string | null>(null);
  readonly localizacao = signal<Localizacao | null>(null);
  readonly erroLocalizacao = signal<string | null>(null);
  readonly erroCaptura = signal<string | null>(null);
  readonly foto = signal<(FotoCapturada & { previa: string }) | null>(null);
  readonly podeFotografar = computed(() => this.camera() !== null && this.localizacao() !== null);

  private observadorGps: number | null = null;
  private destruido = false;

  ngOnInit(): void {
    void this.abrirCamera();
    this.obterLocalizacao();
  }

  ngOnDestroy(): void {
    this.destruido = true;
    this.pararGps();
    this.camera()?.getTracks().forEach(t => t.stop());
    this.descartarFoto();
  }

  async abrirCamera(): Promise<void> {
    this.erroCamera.set(null);
    try {
      if (!navigator.mediaDevices) {
        throw new DOMException('', 'NotFoundError');
      }
      const camera = await navigator.mediaDevices.getUserMedia({
        video: { facingMode: 'environment', width: { ideal: 1920 }, height: { ideal: 1080 } }
      });
      // A pessoa pode ter cancelado enquanto o navegador pedia a permissão.
      if (this.destruido) {
        camera.getTracks().forEach(t => t.stop());
        return;
      }
      this.camera.set(camera);
    } catch (erro) {
      this.erroCamera.set(mensagemDeErroCamera(erro));
    }
  }

  /** Acompanha a posição enquanto a câmera está aberta, para a foto levar a mais recente. */
  obterLocalizacao(): void {
    this.pararGps();
    this.erroLocalizacao.set(null);
    this.observadorGps = navigator.geolocation.watchPosition(
      ({ coords }) => {
        this.erroLocalizacao.set(null);
        this.localizacao.set({ latitude: coords.latitude, longitude: coords.longitude });
      },
      erro => {
        // Sinal perdido por um instante não descarta a posição já obtida. Permissão negada, sim.
        if (this.localizacao() && erro.code !== erro.PERMISSION_DENIED) {
          return;
        }
        this.localizacao.set(null);
        this.erroLocalizacao.set(mensagemDeErroLocalizacao(erro));
      },
      { enableHighAccuracy: true, timeout: 20_000 }
    );
  }

  usarLocalizacaoTeste(): void {
    this.pararGps();
    this.erroLocalizacao.set(null);
    this.localizacao.set(LOCALIZACAO_TESTE);
  }

  fotografar(video: HTMLVideoElement): void {
    const quadro = document.createElement('canvas');
    quadro.width = video.videoWidth;
    quadro.height = video.videoHeight;
    quadro.getContext('2d')!.drawImage(video, 0, 0);
    quadro.toBlob(
      imagem =>
        imagem
          ? this.definirFoto(imagem)
          : this.erroCaptura.set('A câmera ainda não está pronta. Tente de novo.'),
      'image/jpeg',
      0.92
    );
  }

  escolherArquivoTeste(campo: HTMLInputElement): void {
    const arquivo = campo.files?.[0];
    campo.value = '';
    if (arquivo) {
      this.definirFoto(arquivo);
    }
  }

  descartarFoto(): void {
    const foto = this.foto();
    if (foto) {
      URL.revokeObjectURL(foto.previa);
      this.foto.set(null);
    }
  }

  enviar(foto: FotoCapturada): void {
    this.confirmada.emit(foto);
  }

  private definirFoto(arquivo: Blob): void {
    const localizacao = this.localizacao();
    if (this.destruido || !localizacao) {
      return;
    }
    this.erroCaptura.set(null);
    this.foto.set({
      clientId: crypto.randomUUID(),
      arquivo,
      ...localizacao,
      previa: URL.createObjectURL(arquivo)
    });
  }

  private pararGps(): void {
    if (this.observadorGps !== null) {
      navigator.geolocation.clearWatch(this.observadorGps);
      this.observadorGps = null;
    }
  }
}

function mensagemDeErroCamera(erro: unknown): string {
  const nome = erro instanceof DOMException ? erro.name : '';
  if (nome === 'NotAllowedError') {
    return 'O acesso à câmera está bloqueado. Libere a câmera para este site no navegador e tente de novo.';
  }
  if (nome === 'NotFoundError') {
    return 'Nenhuma câmera foi encontrada neste aparelho.';
  }
  return 'Não foi possível abrir a câmera. Verifique se outro programa está usando e tente de novo.';
}

function mensagemDeErroLocalizacao(erro: GeolocationPositionError): string {
  if (erro.code === erro.PERMISSION_DENIED) {
    return 'O acesso à localização está bloqueado. Libere a localização para este site no navegador e tente de novo.';
  }
  return 'Não foi possível obter a localização. Verifique se ela está ligada no aparelho e tente de novo.';
}
