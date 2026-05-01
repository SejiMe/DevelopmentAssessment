import { Navigate, Route, Routes } from "react-router-dom";
import { AppLayout } from "./components/app/AppLayout";
import { CustomersPage } from "./features/customers/CustomersPage";
import { EventsPage } from "./features/events/EventsPage";
import { OnboardingPage } from "./features/onboarding/OnboardingPage";

function App() {
  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route index element={<Navigate to="/customers" replace />} />
        <Route path="customers" element={<CustomersPage />} />
        <Route path="events" element={<EventsPage />} />
        <Route path="onboarding" element={<OnboardingPage />} />
        <Route path="*" element={<Navigate to="/customers" replace />} />
      </Route>
    </Routes>
  );
}

export default App;
