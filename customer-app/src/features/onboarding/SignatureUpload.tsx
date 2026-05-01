import { Eraser, Upload } from "lucide-react";
import { type PointerEvent, useRef, useState } from "react";
import { uploadCustomerSignature } from "../../api/onboardedCustomers";
import { Button } from "../../components/ui/button";

type SignatureUploadProps = {
  onboardedCustomerId: string;
  onUploaded: () => Promise<unknown>;
};

const canvasWidth = 520;
const canvasHeight = 180;

export function SignatureUpload({ onboardedCustomerId, onUploaded }: SignatureUploadProps) {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const isDrawingRef = useRef(false);
  const [hasSignature, setHasSignature] = useState(false);
  const [saving, setSaving] = useState(false);

  function getCanvasPoint(event: PointerEvent<HTMLCanvasElement>) {
    const canvas = event.currentTarget;
    const rect = canvas.getBoundingClientRect();

    return {
      x: ((event.clientX - rect.left) / rect.width) * canvasWidth,
      y: ((event.clientY - rect.top) / rect.height) * canvasHeight,
    };
  }

  function startDrawing(event: PointerEvent<HTMLCanvasElement>) {
    const canvas = event.currentTarget;
    const context = canvas.getContext("2d");
    if (!context) return;

    canvas.setPointerCapture(event.pointerId);
    const point = getCanvasPoint(event);
    isDrawingRef.current = true;
    context.beginPath();
    context.moveTo(point.x, point.y);
  }

  function draw(event: PointerEvent<HTMLCanvasElement>) {
    if (!isDrawingRef.current) return;

    const context = event.currentTarget.getContext("2d");
    if (!context) return;

    const point = getCanvasPoint(event);
    context.lineWidth = 2.5;
    context.lineCap = "round";
    context.lineJoin = "round";
    context.strokeStyle = "#171717";
    context.lineTo(point.x, point.y);
    context.stroke();
    setHasSignature(true);
  }

  function stopDrawing(event: PointerEvent<HTMLCanvasElement>) {
    if (event.currentTarget.hasPointerCapture(event.pointerId)) {
      event.currentTarget.releasePointerCapture(event.pointerId);
    }
    isDrawingRef.current = false;
  }

  function clearSignature() {
    const canvas = canvasRef.current;
    const context = canvas?.getContext("2d");
    if (!canvas || !context) return;

    context.clearRect(0, 0, canvasWidth, canvasHeight);
    setHasSignature(false);
  }

  async function handleUpload() {
    const canvas = canvasRef.current;
    if (!canvas || !hasSignature) return;

    setSaving(true);
    try {
      const signatureBlob = await getCanvasBlob(canvas);
      await uploadCustomerSignature(onboardedCustomerId, signatureBlob);
      clearSignature();
      await onUploaded();
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="grid min-w-72 gap-2">
      <canvas
        ref={canvasRef}
        width={canvasWidth}
        height={canvasHeight}
        className="h-28 w-full touch-none rounded-lg border border-border bg-white"
        onPointerDown={startDrawing}
        onPointerMove={draw}
        onPointerUp={stopDrawing}
        onPointerCancel={stopDrawing}
        aria-label="Customer signature pad"
      />
      <div className="flex flex-wrap gap-2">
        <Button type="button" size="sm" variant="secondary" onClick={clearSignature} disabled={!hasSignature || saving}>
          <Eraser className="h-3.5 w-3.5" />
          Clear
        </Button>
        <Button type="button" size="sm" disabled={!hasSignature || saving} onClick={() => void handleUpload()}>
          <Upload className="h-3.5 w-3.5" />
          {saving ? "Uploading" : "Upload"}
        </Button>
      </div>
    </div>
  );
}

function getCanvasBlob(canvas: HTMLCanvasElement) {
  return new Promise<Blob>((resolve, reject) => {
    canvas.toBlob((blob) => {
      if (!blob) {
        reject(new Error("Unable to convert signature to image."));
        return;
      }

      resolve(blob);
    }, "image/png");
  });
}
