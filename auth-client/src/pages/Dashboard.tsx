import { Container, Typography, Paper, Box } from '@mui/material';
import { useAuth } from '../contexts/AuthContext';

export default function Dashboard() {
    const { user, isAuthenticated } = useAuth();

    return (
        <Container component="main" maxWidth="lg">
            <Box sx={{ mt: 4 }}>
                <Paper sx={{ p: 4 }}>
                    <Typography variant="h4" component="h1" gutterBottom>
                        Dashboard
                    </Typography>
                    <Typography variant="h6" color="success.main" gutterBottom>
                        ✓ Successfully logged in!
                    </Typography>
                    <Typography variant="body1">
                        Authentication Status: {isAuthenticated ? 'Authenticated' : 'Not Authenticated'}
                    </Typography>
                    {user && (
                        <Typography variant="body1" sx={{ mt: 2 }}>
                            Logged in as: {user.email}
                        </Typography>
                    )}
                </Paper>
            </Box>
        </Container>
    );
}