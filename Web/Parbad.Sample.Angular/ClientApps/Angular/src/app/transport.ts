import type { GatewayTransporter } from './payment.service';

// Takes the customer to the gateway, the same way Parbad does it in a server-rendered page.
export function transportToGateway(transporter: GatewayTransporter) {
  if (transporter.type === 'Redirect') {
    window.location.assign(transporter.url);
    return;
  }

  // The gateway expects a posted form, so build a hidden form and submit it.
  const form = document.createElement('form');
  form.method = 'post';
  form.action = transporter.url;

  for (const field of transporter.form ?? []) {
    const input = document.createElement('input');
    input.type = 'hidden';
    input.name = field.key;
    input.value = field.value;
    form.append(input);
  }

  document.body.append(form);
  form.submit();
}
