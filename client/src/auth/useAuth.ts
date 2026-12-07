import { useSyncExternalStore } from "react";

const TOKEN_KEY = "zd_token";
const SESSION_KEY = "zd_session";
const listeners = new Set<() => void>();

function emit() {
  listeners.forEach((listener) => listener());
}

function subscribe(listener: () => void) {
  listeners.add(listener);
  return () => listeners.delete(listener);
}

export function getToken() {
  if (typeof window === "undefined") {
    return null;
  }
  return window.localStorage.getItem(TOKEN_KEY);
}

export function hasSession() {
  if (typeof window === "undefined") {
    return false;
  }
  return window.localStorage.getItem(SESSION_KEY) === "1";
}

export function setToken(token: string) {
  window.localStorage.setItem(TOKEN_KEY, token);
  window.localStorage.removeItem(SESSION_KEY);
  emit();
}

export function setSession() {
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.setItem(SESSION_KEY, "1");
  emit();
}

export function clearToken() {
  window.localStorage.removeItem(TOKEN_KEY);
  emit();
}

export function clearSession() {
  window.localStorage.removeItem(SESSION_KEY);
  emit();
}

export function clearAuth() {
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.removeItem(SESSION_KEY);
  emit();
}

export function useAuth() {
  const token = useSyncExternalStore(subscribe, getToken, () => null);
  const session = useSyncExternalStore(subscribe, hasSession, () => false);

  return {
    token,
    hasSession: session,
    isAuthenticated: Boolean(token) || session,
    setToken,
    setSession,
    clearToken,
    clearSession,
    clearAuth,
  };
}
