import { CalendarDays, ClipboardCheck, Users } from "lucide-react";
import { NavLink, Outlet } from "react-router-dom";
import { cn } from "../../lib/utils";

const links = [
  { to: "/customers", label: "Customers", icon: Users },
  { to: "/events", label: "Events", icon: CalendarDays },
  { to: "/onboarding", label: "Onboarding", icon: ClipboardCheck },
];

export function AppLayout() {
  return (
    <div className="min-h-screen bg-neutral-50 text-neutral-950">
      <aside className="fixed inset-y-0 left-0 hidden w-64 border-r border-neutral-200 bg-white lg:block">
        <div className="border-b border-neutral-200 px-6 py-5">
          <p className="text-sm font-semibold uppercase text-neutral-500">Customer Ops</p>
          <p className="mt-1 text-lg font-semibold">Registration System</p>
        </div>
        <nav className="space-y-1 p-3">
          {links.map((link) => (
            <NavLink
              key={link.to}
              to={link.to}
              className={({ isActive }) =>
                cn(
                  "flex h-10 items-center gap-3 rounded-md px-3 text-sm font-medium text-neutral-600 hover:bg-neutral-100 hover:text-neutral-950",
                  isActive && "bg-slate-300 text-white hover:bg-mist-500",
                )
              }
            >
              <link.icon className="h-4 w-4" />
              {link.label}
            </NavLink>
          ))}
        </nav>
      </aside>

      <div className="lg:pl-64">
        <header className="sticky top-0 z-10 border-b border-neutral-200 bg-white/95 px-4 py-3 backdrop-blur lg:hidden">
          <p className="text-sm font-semibold">Customer Ops</p>
          <nav className="mt-3 grid grid-cols-3 gap-1">
            {links.map((link) => (
              <NavLink
                key={link.to}
                to={link.to}
                className={({ isActive }) =>
                  cn(
                    "flex h-10 items-center justify-center rounded-md text-neutral-600",
                    isActive && "bg-neutral-950 text-white",
                  )
                }
                title={link.label}
              >
                <link.icon className="h-4 w-4" />
              </NavLink>
            ))}
          </nav>
        </header>
        <main className="mx-auto flex w-full max-w-7xl flex-col gap-6 px-4 py-6 md:px-6 lg:px-8">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
