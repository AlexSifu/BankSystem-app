import { setupZoneTestEnv } from 'jest-preset-angular/setup-env/zone';
setupZoneTestEnv();

const g: any = globalThis;
if (!g.atob) g.atob = (d: string) => Buffer.from(d, 'base64').toString('binary');
if (!g.btoa) g.btoa = (d: string) => Buffer.from(d, 'binary').toString('base64');
if (!g.URL) g.URL = {} as any;
if (!g.URL.createObjectURL) g.URL.createObjectURL = jest.fn(() => 'blob:mock');
if (!g.URL.revokeObjectURL) g.URL.revokeObjectURL = jest.fn();
if (!g.crypto) g.crypto = {} as any;
if (!g.crypto.randomUUID) g.crypto.randomUUID = () => '00000000-0000-4000-8000-000000000000';
if (!g.matchMedia) g.matchMedia = () => ({ matches: false, addListener: () => {}, removeListener: () => {} });
if (!g.scrollTo) g.scrollTo = () => {};
