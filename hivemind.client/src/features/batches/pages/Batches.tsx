import BatchGrid from '../components/BatchGrid';
import ResultGrid from '../components/ResultGrid';
import CustomTabGroup from '@/components/TabGroup';
import Container from '@mui/material/Container';
import Header from '@/components/Header';
import Box from '@mui/material/Box';
import { Typography } from '@mui/material';
import BatchCreateDialog from '../components/BatchDialog';
import { useBatchCreateHook } from '../hooks/batchhooks';
import { availableProgramStrategiesQueryOptions } from '../api/queryOptions';
import { useQuery } from '@tanstack/react-query';
import { schedulerStatusQueryOptions } from '../api/queryOptions';

const BatchesPage = () => {
    const { mutate: createBatch } = useBatchCreateHook();
    const { data } = useQuery(availableProgramStrategiesQueryOptions());
    const { data: schedulerStatus } = useQuery(schedulerStatusQueryOptions());

    return (
        <Container disableGutters maxWidth={false}>
            <Header Title={`Schedule Batches`}>
                {data && <BatchCreateDialog createBatch={createBatch} availablePrograms={data}/>}
            </Header>
            <Box sx={{width: '80%', border: 1, borderColor: 'secondary.main', color: 'secondary.main', padding: '5px;', textAlign: 'center', borderRadius: '5px', margin: '10px auto'}}>
                <Typography>Scheduler Status: {schedulerStatus ? `${schedulerStatus.message}` : "No scheduler activity"}</Typography>
            </Box>
            <Container sx={{ mt: 5, width: '100%' }} disableGutters>
                <CustomTabGroup>
                    <BatchGrid data-label="Batches"/>
                    <ResultGrid data-label="Results"/>
                </CustomTabGroup>
            </Container>
        </Container>
    )
}

export default BatchesPage;