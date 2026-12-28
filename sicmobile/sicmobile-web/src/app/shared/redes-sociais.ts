import { NomeIcone } from './icone/icones';

/** Perfis oficiais do Governo de SP, os mesmos do cabeçalho padrão usado no LPIE. */
export const REDES_SOCIAIS: readonly { nome: string; icone: NomeIcone; url: string }[] = [
  { nome: 'Flickr', icone: 'flickr', url: 'https://www.flickr.com/governosp/' },
  { nome: 'LinkedIn', icone: 'linkedin', url: 'https://www.linkedin.com/company/governosp/' },
  { nome: 'TikTok', icone: 'tiktok', url: 'https://www.tiktok.com/@governosp' },
  { nome: 'X (Twitter)', icone: 'twitter', url: 'https://www.twitter.com/governosp/' },
  { nome: 'YouTube', icone: 'youtube', url: 'https://www.youtube.com/governosp/' },
  { nome: 'Instagram', icone: 'instagram', url: 'https://www.instagram.com/governosp/' },
  { nome: 'Facebook', icone: 'facebook', url: 'https://www.facebook.com/governosp/' }
];
