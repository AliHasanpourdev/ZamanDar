import { useState } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { CalendarDays, LogOut } from "lucide-react";
import { Link, Outlet, useNavigate } from "react-router-dom";
import { logout } from "@/api/auth";
import { useAuth } from "@/auth/useAuth";
import { Button } from "@/components/ui/button";

export function Layout() {
  const { clearAuth } = useAuth();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [loggingOut, setLoggingOut] = useState(false);

  async function handleLogout() {
    setLoggingOut(true);
    await logout().catch(() => undefined);
    clearAuth();
    queryClient.clear();
    navigate("/login", { replace: true });
    setLoggingOut(false);
  }

  return (
    <div className="min-h-screen bg-background">
      <header className="sticky top-0 z-40 border-b bg-background/90 backdrop-blur">
        <div className="mx-auto flex h-16 max-w-6xl items-center justify-between gap-4 px-4 sm:px-6">
          <Link to="/" className="flex items-center gap-2 font-semibold">
            <span className="flex size-9 items-center justify-center rounded-lg bg-primary text-primary-foreground">
              <CalendarDays className="size-5" />
            </span>
            <span className="text-lg tracking-tight">ZamanDar</span>
          </Link>
          <Button
            variant="ghost"
            size="sm"
            onClick={handleLogout}
            disabled={loggingOut}
          >
            <LogOut />
            Logout
          </Button>
        </div>
      </header>
      <main className="mx-auto w-full max-w-6xl px-4 py-8 sm:px-6">
        <Outlet />
      </main>
    </div>
  );
}
