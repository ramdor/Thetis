// MW0LGE(ai) Source order is shared with VacRouter.cs.
#pragma once
enum vac_source
{
	VAC_MAIN, VAC_SUB, VAC_RX2, VAC_MON, VAC_MIC, VAC_TX, VAC_SPEAKERS, VAC_CW,
	VAC_IQ1, VAC_IQ2, VAC_SOURCES
};

extern volatile LONG vac_sources[VAC_SOURCES];
extern volatile LONG vac_matrix;
extern volatile LONG vac_inputs;
extern volatile LONG vac_tx;
extern volatile LONG vac_bypass;

void vac_feed(int source, int size, double* data);
void vac_pair(int first, int second, int size, double* a, double* b);
void vac_refresh(void);
void vac_adjust(int id, int setting, double value);
int vac_control_flag(int id, int* flag); // MW0LGE(ai)
int vac_diagnostics(int id, int* under, int* over, double* var, int* ring, int* fill, int reset);
void vac_shutdown(void);
void vac_input(int selected, int size, double* data);
void vac_callback(int id, double* input, double* output, int size);
void vac_detach(int id);
#define VAC_FEED(source, size, data) do { if (vac_sources[source]) vac_feed(source, size, data); } while (0)
